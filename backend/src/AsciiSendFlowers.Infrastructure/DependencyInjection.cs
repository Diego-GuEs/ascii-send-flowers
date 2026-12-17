using AsciiSendFlowers.Application.Abstractions;
using AsciiSendFlowers.Application.Bouquets;
using AsciiSendFlowers.Application.Services;
using AsciiSendFlowers.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AsciiSendFlowers.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<IBouquetRepository, EfBouquetRepository>();
        services.AddSingleton<IShortCodeGenerator, RandomShortCodeGenerator>();
        services.AddScoped<BouquetService>();
        return services;
    }
}
