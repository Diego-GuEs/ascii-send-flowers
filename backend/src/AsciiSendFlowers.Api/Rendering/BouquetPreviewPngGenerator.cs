using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;

namespace AsciiSendFlowers.Api.Rendering;

public static class BouquetPreviewPngGenerator
{
    public const int Width = 600;
    public const int Height = 315;

    private static readonly (double X, double Height, double Size, (byte R, byte G, byte B) Color)[] Ramo =
    [
        (0.50, 0.56, 0.16, (0xe8, 0x34, 0x4a)),
        (0.27, 0.45, 0.14, (0xf2, 0xe4, 0xa2)),
        (0.73, 0.46, 0.14, (0xd4, 0x3c, 0xbc)),
        (0.37, 0.31, 0.125, (0xdc, 0xc0, 0xa0)),
        (0.63, 0.30, 0.125, (0xff, 0x6a, 0x5c)),
    ];

    private static readonly byte[] LazyPng = BuildPng();

    public static byte[] Generate() => LazyPng;

    private static byte[] BuildPng()
    {
        const int stride = 1 + Width * 3;
        var raw = new byte[Height * stride];

        // Fondo #07060a con filtro 0 al principio de cada fila
        for (var y = 0; y < Height; y++)
        {
            var rowStart = y * stride;
            raw[rowStart] = 0;
            for (var x = 0; x < Width; x++)
            {
                var p = rowStart + 1 + x * 3;
                raw[p] = 0x07;
                raw[p + 1] = 0x06;
                raw[p + 2] = 0x0a;
            }
        }

        double unit = Math.Min(Width, Height);
        double spread = Math.Min(Width, Height * 1.15);
        double centerX = Width / 2.0;

        foreach (var flor in Ramo)
        {
            double fx = centerX + (flor.X - 0.5) * spread;
            double fy = Height - flor.Height * Height;
            double size = unit * flor.Size;
            double ctrlX = centerX + (fx - centerX) * 0.3;
            double ctrlY = Height + (fy - Height) * 0.5;

            DrawQuadraticStem(raw, stride, centerX, Height, ctrlX, ctrlY, fx, fy, 4.0, (0x3c, 0xa3, 0x36));
            DrawFlowerHead(raw, stride, fx, fy, size, flor.Color);
        }

        using var ms = new MemoryStream();
        ms.Write([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);

        var ihdr = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(ihdr.AsSpan(0, 4), Width);
        BinaryPrimitives.WriteInt32BigEndian(ihdr.AsSpan(4, 4), Height);
        ihdr[8] = 8;  // 8 bits por canal
        ihdr[9] = 2;  // RGB
        ihdr[10] = 0; // Deflate
        ihdr[11] = 0; // Filtro adaptativo
        ihdr[12] = 0; // Sin entrelazado
        WriteChunk(ms, "IHDR", ihdr);

        byte[] compressed;
        using (var zlibOut = new MemoryStream())
        {
            using (var zlib = new ZLibStream(zlibOut, CompressionLevel.Optimal, leaveOpen: true))
            {
                zlib.Write(raw, 0, raw.Length);
            }
            compressed = zlibOut.ToArray();
        }
        WriteChunk(ms, "IDAT", compressed);
        WriteChunk(ms, "IEND", []);

        return ms.ToArray();
    }

    private static void DrawQuadraticStem(
        byte[] raw,
        int stride,
        double x0, double y0,
        double x1, double y1,
        double x2, double y2,
        double radius,
        (byte R, byte G, byte B) color)
    {
        const int steps = 140;
        for (var i = 0; i <= steps; i++)
        {
            double t = i / (double)steps;
            double u = 1 - t;
            double x = u * u * x0 + 2 * u * t * x1 + t * t * x2;
            double y = u * u * y0 + 2 * u * t * y1 + t * t * y2;
            FillCircle(raw, stride, x, y, radius, color);
        }
    }

    private static void DrawFlowerHead(
        byte[] raw,
        int stride,
        double cx,
        double cy,
        double size,
        (byte R, byte G, byte B) color)
    {
        const int petals = 6;
        for (var i = 0; i < petals; i++)
        {
            double angle = i / (double)petals * Math.PI * 2 - Math.PI / 2;
            double px = cx + Math.Cos(angle) * size * 0.56;
            double py = cy + Math.Sin(angle) * size * 0.56;
            FillCircle(raw, stride, px, py, size * 0.36, color);
        }

        FillCircle(raw, stride, cx, cy, size * 0.24, (0xff, 0xd8, 0x4d));
    }

    private static void FillCircle(
        byte[] raw,
        int stride,
        double cx,
        double cy,
        double radius,
        (byte R, byte G, byte B) color)
    {
        int minX = Math.Max(0, (int)Math.Floor(cx - radius));
        int maxX = Math.Min(Width - 1, (int)Math.Ceiling(cx + radius));
        int minY = Math.Max(0, (int)Math.Floor(cy - radius));
        int maxY = Math.Min(Height - 1, (int)Math.Ceiling(cy + radius));
        double r2 = radius * radius;

        for (var y = minY; y <= maxY; y++)
        {
            double dy = y - cy;
            for (var x = minX; x <= maxX; x++)
            {
                double dx = x - cx;
                if (dx * dx + dy * dy <= r2)
                {
                    var p = y * stride + 1 + x * 3;
                    raw[p] = color.R;
                    raw[p + 1] = color.G;
                    raw[p + 2] = color.B;
                }
            }
        }
    }

    private static void WriteChunk(Stream output, string type, ReadOnlySpan<byte> data)
    {
        Span<byte> lengthBytes = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(lengthBytes, data.Length);
        output.Write(lengthBytes);

        Span<byte> typeBytes = stackalloc byte[4];
        Encoding.ASCII.GetBytes(type, typeBytes);
        output.Write(typeBytes);
        output.Write(data);

        uint crc = ComputeCrc32(typeBytes, data);
        Span<byte> crcBytes = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(crcBytes, crc);
        output.Write(crcBytes);
    }

    private static uint ComputeCrc32(ReadOnlySpan<byte> typeBytes, ReadOnlySpan<byte> data)
    {
        uint crc = 0xFFFFFFFFu;
        crc = UpdateCrc32(crc, typeBytes);
        crc = UpdateCrc32(crc, data);
        return crc ^ 0xFFFFFFFFu;
    }

    private static uint UpdateCrc32(uint crc, ReadOnlySpan<byte> bytes)
    {
        foreach (var b in bytes)
        {
            crc ^= b;
            for (var k = 0; k < 8; k++)
            {
                crc = (crc & 1) != 0 ? (crc >> 1) ^ 0xEDB88320u : crc >> 1;
            }
        }
        return crc;
    }
}
