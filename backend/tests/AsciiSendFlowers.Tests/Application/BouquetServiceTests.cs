using AsciiSendFlowers.Application.Abstractions;
using AsciiSendFlowers.Application.Bouquets;
using AsciiSendFlowers.Application.Services;
using AsciiSendFlowers.Domain.Entities;
using Xunit;

namespace AsciiSendFlowers.Tests.Application;

public sealed class BouquetServiceTests
{
    [Fact]
    public async Task CreateAsync_PersistsBouquetAndReturnsResponse()
    {
        var repo = new InMemoryBouquetRepository();
        var generator = new SequenceCodeGenerator("k9x2m7");
        var service = new BouquetService(repo, generator);

        var created = await service.CreateAsync(new CreateBouquetRequest(" Ana ", " Diego ", " ¡Hola! 🌸 "));

        Assert.Equal("k9x2m7", created.Code);
        Assert.Equal("Ana", created.To);
        Assert.Equal("Diego", created.From);
        Assert.Equal("¡Hola! 🌸", created.Note);

        var loaded = await service.GetByCodeAsync("K9X2M7");
        Assert.NotNull(loaded);
        Assert.Equal(created.Code, loaded.Code);
    }

    [Fact]
    public async Task CreateAsync_RetriesWhenGeneratedCodeAlreadyExists()
    {
        var repo = new InMemoryBouquetRepository();
        await repo.AddAsync(Bouquet.Create("dup123", "Luis"));

        var generator = new SequenceCodeGenerator("dup123", "new456");
        var service = new BouquetService(repo, generator);

        var created = await service.CreateAsync(new CreateBouquetRequest("Sofía"));

        Assert.Equal("new456", created.Code);
    }

    [Fact]
    public async Task CreateAsync_ThrowsWhenAllAttemptsCollide()
    {
        var repo = new InMemoryBouquetRepository();
        await repo.AddAsync(Bouquet.Create("taken1", "Luis"));

        var generator = new SequenceCodeGenerator("taken1", "taken1", "taken1", "taken1", "taken1");
        var service = new BouquetService(repo, generator);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateAsync(new CreateBouquetRequest("Sofía")));
    }

    [Fact]
    public async Task GetByCodeAsync_ReturnsNullForBlankOrMissingCode()
    {
        var service = new BouquetService(new InMemoryBouquetRepository(), new SequenceCodeGenerator("abc234"));

        Assert.Null(await service.GetByCodeAsync("   "));
        Assert.Null(await service.GetByCodeAsync("nope99"));
    }

    [Fact]
    public void BuildPreviewMeta_FormatsTitleAndDescriptionForWhatsApp()
    {
        var withNoteAndFrom = new BouquetResponse("abc234", "Ana", "Diego", "Feliz día", DateTimeOffset.UtcNow);
        var meta1 = BouquetService.BuildPreviewMeta(withNoteAndFrom);
        Assert.Equal("Un ramo para Ana 🌸", meta1.Title);
        Assert.Equal("Feliz día — Diego", meta1.Description);

        var onlyFrom = new BouquetResponse("abc234", "Ana", "Diego", "", DateTimeOffset.UtcNow);
        var meta2 = BouquetService.BuildPreviewMeta(onlyFrom);
        Assert.Equal("Enviado por Diego. Toca para abrir tu ramo ASCII.", meta2.Description);

        var onlyTo = new BouquetResponse("abc234", "Ana", "", "", DateTimeOffset.UtcNow);
        var meta3 = BouquetService.BuildPreviewMeta(onlyTo);
        Assert.Equal("Alguien te envió un ramo en arte ASCII. Toca para abrirlo.", meta3.Description);
    }

    [Fact]
    public void RandomShortCodeGenerator_CreatesValidAlphanumericCodes()
    {
        var generator = new RandomShortCodeGenerator();

        var code = generator.Generate();

        Assert.Equal(6, code.Length);
        Assert.All(code, ch => Assert.True(char.IsAsciiLetterOrDigit(ch)));
    }

    private sealed class InMemoryBouquetRepository : IBouquetRepository
    {
        private readonly Dictionary<string, Bouquet> _store = new(StringComparer.Ordinal);

        public Task<Bouquet?> GetByCodeAsync(string code, CancellationToken ct = default) =>
            Task.FromResult(_store.GetValueOrDefault(code));

        public Task<bool> CodeExistsAsync(string code, CancellationToken ct = default) =>
            Task.FromResult(_store.ContainsKey(code));

        public Task AddAsync(Bouquet bouquet, CancellationToken ct = default)
        {
            _store[bouquet.Code] = bouquet;
            return Task.CompletedTask;
        }
    }

    private sealed class SequenceCodeGenerator(params string[] codes) : IShortCodeGenerator
    {
        private int _index;

        public string Generate(int length = 6) =>
            codes[Math.Min(_index++, codes.Length - 1)];
    }
}
