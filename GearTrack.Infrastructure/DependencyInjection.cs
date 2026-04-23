// Plik: src/StockSync.Infrastructure/DependencyInjection.cs
using Npgsql.EntityFrameworkCore.PostgreSQL;
using GearTrack.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace StockSync.Infrastructure;

public static class DependencyInjection
{
    // Słowo "this" przed IServiceCollection tworzy metodę rozszerzającą
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // 1. Baza danych
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContextFactory<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        return services;
    }
}