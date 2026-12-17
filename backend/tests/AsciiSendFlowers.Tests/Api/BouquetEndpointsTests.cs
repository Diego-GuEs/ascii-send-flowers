using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace AsciiSendFlowers.Tests.Api;

public sealed class BouquetEndpointsTests : IClassFixture<BouquetEndpointsTests.BouquetApiFactory>
{
    private readonly HttpClient _client;

    public BouquetEndpointsTests(BouquetApiFactory factory)
    {
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
        });
    }

    [Fact]
    public async Task PostAndGetBouquet_PersistsInSqliteAndReturnsShortUrl()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/bouquets", new
        {
            to = "  Ana ",
            from = "Diego",
            note = "Feliz día 🌷"
        });

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var code = created.GetProperty("code").GetString();
        var shortUrl = created.GetProperty("shortUrl").GetString();

        Assert.False(string.IsNullOrWhiteSpace(code));
        Assert.EndsWith($"/r/{code}", shortUrl);

        var getResponse = await _client.GetAsync($"/api/bouquets/{code}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var loaded = await getResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Ana", loaded.GetProperty("to").GetString());
        Assert.Equal("Diego", loaded.GetProperty("from").GetString());
        Assert.Equal("Feliz día 🌷", loaded.GetProperty("note").GetString());
    }

    [Fact]
    public async Task PostBouquet_ReturnsBadRequestWhenToIsEmpty()
    {
        var response = await _client.PostAsJsonAsync("/api/bouquets", new
        {
            to = "   ",
            from = "Diego",
            note = "Hola"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetShortRoute_ReturnsOpenGraphHtmlAndRedirectsToFlores()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/bouquets", new
        {
            to = "Sofía",
            from = "Luis",
            note = "Mensaje secreto"
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var code = created.GetProperty("code").GetString()!;

        var previewResponse = await _client.GetAsync($"/r/{code}");
        Assert.Equal(HttpStatusCode.OK, previewResponse.StatusCode);
        Assert.Equal("text/html", previewResponse.Content.Headers.ContentType?.MediaType);

        var html = await previewResponse.Content.ReadAsStringAsync();
        Assert.Contains("og:title", html);
        Assert.Contains(WebUtility.HtmlEncode("Un ramo para ti 🌷"), html);
        Assert.Contains(WebUtility.HtmlEncode("Alguien te envió un ramo en arte ASCII. Toca para abrirlo."), html);
        Assert.DoesNotContain("Sofía", html);
        Assert.DoesNotContain(WebUtility.HtmlEncode("Sofía"), html);
        Assert.DoesNotContain("Luis", html);
        Assert.DoesNotContain("Mensaje secreto", html);
        Assert.Contains($"/api/bouquets/{code}/preview.png", html);
        Assert.Contains($"/flores.html?c={code}", html);
    }

    [Fact]
    public async Task GetShortRoute_ReturnsNotFoundForUnknownCode()
    {
        var response = await _client.GetAsync("/r/noexiste");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetPreviewPng_ReturnsValidPngBytes()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/bouquets", new
        {
            to = "María"
        });
        createResponse.EnsureSuccessStatusCode();
        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var code = created.GetProperty("code").GetString()!;

        var pngResponse = await _client.GetAsync($"/api/bouquets/{code}/preview.png");

        Assert.Equal(HttpStatusCode.OK, pngResponse.StatusCode);
        Assert.Equal("image/png", pngResponse.Content.Headers.ContentType?.MediaType);

        var bytes = await pngResponse.Content.ReadAsByteArrayAsync();
        Assert.True(bytes.Length > 100);
        Assert.Equal([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A], bytes[..8]);
    }

    public sealed class BouquetApiFactory : WebApplicationFactory<Program>
    {
        private readonly string _dbPath = Path.Combine(
            Path.GetTempPath(),
            $"ascii-flowers-test-{Guid.NewGuid():N}.db");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = $"Data Source={_dbPath};Pooling=False",
                    ["FrontendBaseUrl"] = "",
                });
            });
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing && File.Exists(_dbPath))
            {
                try
                {
                    File.Delete(_dbPath);
                }
                catch
                {
                    // Ignorar si el archivo sigue bloqueado brevemente al cerrar el test host
                }
            }
        }
    }
}
