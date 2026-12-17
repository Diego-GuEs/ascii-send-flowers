using AsciiSendFlowers.Domain.Entities;

namespace AsciiSendFlowers.Application.Abstractions;

public interface IBouquetRepository
{
    Task<Bouquet?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task<bool> CodeExistsAsync(string code, CancellationToken ct = default);
    Task AddAsync(Bouquet bouquet, CancellationToken ct = default);
}
