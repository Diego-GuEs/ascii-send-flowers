using System.Text;

namespace AsciiSendFlowers.Domain.Entities;

public sealed class Bouquet
{
    public const int MaxToLength = 40;
    public const int MaxFromLength = 40;
    public const int MaxNoteLength = 140;
    public const int MinCodeLength = 5;
    public const int MaxCodeLength = 12;

    public Guid Id { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string To { get; private set; } = string.Empty;
    public string From { get; private set; } = string.Empty;
    public string Note { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }

    private Bouquet()
    {
    }

    private Bouquet(Guid id, string code, string to, string from, string note, DateTimeOffset createdAt)
    {
        Id = id;
        Code = code;
        To = to;
        From = from;
        Note = note;
        CreatedAt = createdAt;
    }

    public static string CleanText(string? value, int maxLength)
    {
        if (string.IsNullOrEmpty(value) || maxLength <= 0)
            return string.Empty;

        var builder = new StringBuilder(value.Length);
        var pendingSpace = false;

        foreach (var ch in value)
        {
            if (ch <= '\u001f' || ch == '\u007f')
                continue;

            if (char.IsWhiteSpace(ch))
            {
                if (builder.Length > 0)
                    pendingSpace = true;
                continue;
            }

            if (pendingSpace)
            {
                builder.Append(' ');
                pendingSpace = false;
            }

            builder.Append(ch);
        }

        if (builder.Length <= maxLength)
            return builder.ToString();

        var length = maxLength;
        if (char.IsHighSurrogate(builder[length - 1]))
            length--;

        return length > 0 ? builder.ToString(0, length) : string.Empty;
    }

    public static Bouquet Create(
        string code,
        string? to,
        string? from = null,
        string? note = null,
        DateTimeOffset? createdAt = null)
    {
        var normalizedCode = (code ?? string.Empty).Trim().ToLowerInvariant();
        if (normalizedCode.Length < MinCodeLength ||
            normalizedCode.Length > MaxCodeLength ||
            !normalizedCode.All(char.IsAsciiLetterOrDigit))
        {
            throw new ArgumentException(
                $"El código corto debe tener entre {MinCodeLength} y {MaxCodeLength} caracteres alfanuméricos ASCII.",
                nameof(code));
        }

        var cleanTo = CleanText(to, MaxToLength);
        if (string.IsNullOrEmpty(cleanTo))
            throw new ArgumentException("El destinatario es obligatorio.", nameof(to));

        var cleanFrom = CleanText(from, MaxFromLength);
        var cleanNote = CleanText(note, MaxNoteLength);

        return new Bouquet(
            Guid.NewGuid(),
            normalizedCode,
            cleanTo,
            cleanFrom,
            cleanNote,
            createdAt ?? DateTimeOffset.UtcNow);
    }
}
