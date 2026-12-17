using AsciiSendFlowers.Application.Abstractions;
using AsciiSendFlowers.Domain.Entities;

namespace AsciiSendFlowers.Application.Bouquets;

public sealed class BouquetService(
    IBouquetRepository repository,
    IShortCodeGenerator codeGenerator)
{
    private const int MaxCollisionAttempts = 5;

    public async Task<BouquetResponse> CreateAsync(CreateBouquetRequest request, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        for (var attempt = 0; attempt < MaxCollisionAttempts; attempt++)
        {
            var code = codeGenerator.Generate();
            if (await repository.CodeExistsAsync(code, ct))
                continue;

            var bouquet = Bouquet.Create(code, request.To, request.From, request.Note);
            await repository.AddAsync(bouquet, ct);
            return Map(bouquet);
        }

        throw new InvalidOperationException("No se pudo generar un código corto único después de varios intentos.");
    }

    public async Task<BouquetResponse?> GetByCodeAsync(string? code, CancellationToken ct = default)
    {
        var normalized = (code ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrEmpty(normalized))
            return null;

        var bouquet = await repository.GetByCodeAsync(normalized, ct);
        return bouquet is null ? null : Map(bouquet);
    }

    public static BouquetPreviewMeta BuildPreviewMeta(BouquetResponse bouquet)
    {
        ArgumentNullException.ThrowIfNull(bouquet);

        var title = $"Un ramo para {bouquet.To} 🌸";
        var description = (string.IsNullOrEmpty(bouquet.Note), string.IsNullOrEmpty(bouquet.From)) switch
        {
            (false, false) => $"{bouquet.Note} — {bouquet.From}",
            (false, true) => bouquet.Note,
            (true, false) => $"Enviado por {bouquet.From}. Toca para abrir tu ramo ASCII.",
            (true, true) => "Alguien te envió un ramo en arte ASCII. Toca para abrirlo.",
        };

        return new BouquetPreviewMeta(title, description);
    }

    private static BouquetResponse Map(Bouquet bouquet) =>
        new(bouquet.Code, bouquet.To, bouquet.From, bouquet.Note, bouquet.CreatedAt);
}
