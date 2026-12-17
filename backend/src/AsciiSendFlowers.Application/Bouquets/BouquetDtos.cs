namespace AsciiSendFlowers.Application.Bouquets;

public sealed record CreateBouquetRequest(string To, string? From = null, string? Note = null);

public sealed record BouquetResponse(
    string Code,
    string To,
    string From,
    string Note,
    DateTimeOffset CreatedAt);

public sealed record BouquetPreviewMeta(string Title, string Description);
