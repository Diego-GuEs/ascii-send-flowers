using AsciiSendFlowers.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AsciiSendFlowers.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Bouquet> Bouquets => Set<Bouquet>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var bouquet = modelBuilder.Entity<Bouquet>();
        bouquet.ToTable("bouquets");
        bouquet.HasKey(b => b.Id);

        bouquet.Property(b => b.Code)
            .IsRequired()
            .HasMaxLength(Bouquet.MaxCodeLength);
        bouquet.HasIndex(b => b.Code).IsUnique();

        bouquet.Property(b => b.To)
            .IsRequired()
            .HasMaxLength(Bouquet.MaxToLength);

        bouquet.Property(b => b.From)
            .IsRequired()
            .HasMaxLength(Bouquet.MaxFromLength);

        bouquet.Property(b => b.Note)
            .IsRequired()
            .HasMaxLength(Bouquet.MaxNoteLength);

        bouquet.Property(b => b.CreatedAt).IsRequired();
    }
}
