using System.Net;
using System.Text.Json;
using AsciiSendFlowers.Api.Rendering;
using AsciiSendFlowers.Application.Bouquets;
using AsciiSendFlowers.Infrastructure;
using AsciiSendFlowers.Infrastructure.Persistence;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=bouquets.db";

builder.Services.AddInfrastructure(connectionString);
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
            .WithMethods("GET", "POST", "OPTIONS")
            .AllowAnyHeader());
});

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders =
        ForwardedHeaders.XForwardedFor |
        ForwardedHeaders.XForwardedProto |
        ForwardedHeaders.XForwardedHost;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

var app = builder.Build();

EnsureSqliteDirectory(connectionString);
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.UseForwardedHeaders();
app.UseCors();
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/health", () => Results.Ok(new { status = "ok" }));

app.MapPost("/api/bouquets", async (
    CreateBouquetRequest request,
    BouquetService service,
    HttpRequest httpRequest,
    CancellationToken ct) =>
{
    try
    {
        var created = await service.CreateAsync(request, ct);
        var publicBaseUrl = GetPublicBaseUrl(httpRequest);
        var shortUrl = $"{publicBaseUrl}/r/{created.Code}";

        return Results.Created($"/api/bouquets/{created.Code}", new
        {
            code = created.Code,
            to = created.To,
            from = created.From,
            note = created.Note,
            createdAt = created.CreatedAt,
            shortUrl,
        });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.MapGet("/api/bouquets/{code}", async (
    string code,
    BouquetService service,
    CancellationToken ct) =>
{
    var bouquet = await service.GetByCodeAsync(code, ct);
    return bouquet is null ? Results.NotFound() : Results.Ok(bouquet);
});

app.MapGet("/api/bouquets/{code}/preview.png", async (
    string code,
    BouquetService service,
    HttpResponse response,
    CancellationToken ct) =>
{
    var bouquet = await service.GetByCodeAsync(code, ct);
    if (bouquet is null)
        return Results.NotFound();

    response.Headers.CacheControl = "public, max-age=86400";
    return Results.File(BouquetPreviewPngGenerator.Generate(), "image/png");
});

app.MapGet("/r/{code}", async (
    string code,
    BouquetService service,
    IConfiguration configuration,
    HttpRequest httpRequest,
    CancellationToken ct) =>
{
    var bouquet = await service.GetByCodeAsync(code, ct);
    if (bouquet is null)
        return Results.NotFound("Ramo no encontrado.");

    var meta = BouquetService.BuildPreviewMeta(bouquet);
    var publicBaseUrl = GetPublicBaseUrl(httpRequest);
    var configuredFrontend = configuration["FrontendBaseUrl"]?.Trim().TrimEnd('/');
    var frontendBase = string.IsNullOrEmpty(configuredFrontend) ? publicBaseUrl : configuredFrontend;

    var encodedCode = Uri.EscapeDataString(bouquet.Code);
    var targetUrl = $"{frontendBase}/flores.html?c={encodedCode}";
    var shareUrl = $"{publicBaseUrl}/r/{encodedCode}";
    var imageUrl = $"{publicBaseUrl}/api/bouquets/{encodedCode}/preview.png";

    var safeTitle = WebUtility.HtmlEncode(meta.Title);
    var safeDesc = WebUtility.HtmlEncode(meta.Description);
    var safeTarget = WebUtility.HtmlEncode(targetUrl);
    var safeShare = WebUtility.HtmlEncode(shareUrl);
    var safeImage = WebUtility.HtmlEncode(imageUrl);
    var jsTarget = JsonSerializer.Serialize(targetUrl);

    var html = $$"""
        <!doctype html>
        <html lang="es">
        <head>
          <meta charset="utf-8">
          <meta name="viewport" content="width=device-width, initial-scale=1">
          <title>{{safeTitle}}</title>
          <meta name="description" content="{{safeDesc}}">
          <meta property="og:type" content="website">
          <meta property="og:title" content="{{safeTitle}}">
          <meta property="og:description" content="{{safeDesc}}">
          <meta property="og:url" content="{{safeShare}}">
          <meta property="og:image" content="{{safeImage}}">
          <meta property="og:image:type" content="image/png">
          <meta property="og:image:width" content="{{BouquetPreviewPngGenerator.Width}}">
          <meta property="og:image:height" content="{{BouquetPreviewPngGenerator.Height}}">
          <meta name="twitter:card" content="summary_large_image">
          <meta name="twitter:title" content="{{safeTitle}}">
          <meta name="twitter:description" content="{{safeDesc}}">
          <meta name="twitter:image" content="{{safeImage}}">
          <meta http-equiv="refresh" content="0;url={{safeTarget}}">
          <style>
            body { margin: 0; min-height: 100vh; display: grid; place-items: center; background: #07060a; color: #efe7da; font-family: Georgia, serif; text-align: center; padding: 1.5rem; }
            a { color: #f2e4a2; }
          </style>
        </head>
        <body>
          <main>
            <p>{{safeTitle}}</p>
            <p><a href="{{safeTarget}}">Abrir tu ramo 🌸</a></p>
          </main>
          <script>window.location.replace({{jsTarget}});</script>
        </body>
        </html>
        """;

    return Results.Content(html, "text/html; charset=utf-8");
});

if (app.Environment.IsDevelopment())
{
    app.MapGet("/flores.html", (HttpRequest req) =>
        Results.Redirect($"http://localhost:5173/flores.html{req.QueryString}"));
}

app.Run();

static string GetPublicBaseUrl(HttpRequest request) =>
    $"{request.Scheme}://{request.Host}{request.PathBase}".TrimEnd('/');

static void EnsureSqliteDirectory(string connectionString)
{
    const string prefix = "Data Source=";
    var index = connectionString.IndexOf(prefix, StringComparison.OrdinalIgnoreCase);
    if (index < 0)
        return;

    var start = index + prefix.Length;
    var end = connectionString.IndexOf(';', start);
    var path = (end >= 0 ? connectionString[start..end] : connectionString[start..]).Trim();

    if (string.IsNullOrEmpty(path) || path.Equals(":memory:", StringComparison.OrdinalIgnoreCase))
        return;

    var fullPath = Path.GetFullPath(path);
    var directory = Path.GetDirectoryName(fullPath);
    if (!string.IsNullOrEmpty(directory))
        Directory.CreateDirectory(directory);
}

public partial class Program;
