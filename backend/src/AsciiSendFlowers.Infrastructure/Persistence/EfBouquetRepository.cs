using AsciiSendFlowers.Application.Abstractions;
using AsciiSendFlowers.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AsciiSendFlowers.Infrastructure.Persistence;

public sealed class EfBouquetRepository(AppDbContext db) : IBouquetRepository
{
    public Task<Bouquet?> GetByCodeAsync(string code, CancellationToken ct = default) =>
        db.Bouquets.AsNoTracking().FirstOrDefaultAsync(b => b.Code == code, ct);

    public Task<bool> CodeExistsAsync(string code, CancellationToken ct = default) =>
        db.Bouquets.AsNoTracking().AnyAsync(b => b.Code == code, ct);

    public async Task AddAsync(Bouquet bouquet, CancellationToken ct = default)
    {
        db.Bouquets.Add(bouquet);
        await db.SaveChangesAsync(ct);
    }
}
