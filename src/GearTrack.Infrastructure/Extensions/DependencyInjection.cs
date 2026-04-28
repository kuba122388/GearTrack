// Plik: src/StockSync.Infrastructure/DependencyInjection.cs
using GearTrack.Application.Common.Interfaces;
using GearTrack.Application.Common.Interfaces.Common;
using GearTrack.Infrastructure.Authentication;
using GearTrack.Infrastructure.Data;
using GearTrack.Infrastructure.Data.Interceptors;
using GearTrack.Infrastructure.Notifications;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using StockSync.Application.Common.Interfaces;
using StockSync.Infrastructure.Authentication;

namespace GearTrack.Infrastructure.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
    this IServiceCollection services,
    IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        // 1. Interceptor jako Singleton! 
        // On sam będzie tworzył scope, żeby pobrać ITenantProvider w locie.
        services.AddSingleton<TenantInterceptor>();

        // 2. Konfiguracja fabryki (Pooling)
        services.AddPooledDbContextFactory<AppDbContext>((sp, options) =>
        {
            // Wyciągamy interceptor (singleton) i dodajemy do opcji
            var interceptor = sp.GetRequiredService<TenantInterceptor>();

            options.UseNpgsql(connectionString)
                   .AddInterceptors(interceptor);
        });

        // 3. Rejestracja IAppDbContext - używamy fabryki, żeby wyciągnąć instancję
        services.AddScoped<IAppDbContext>(sp =>
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext());

        // 4. Pozostałe serwisy
        services.AddScoped<ITenantProvider, TenantProvider>();
        services.AddScoped<IAppDbContextFactory, AppDbContextFactory>(); // jeśli go nadal potrzebujesz
        services.AddScoped<IJwtProvider, JwtProvider>();
        services.AddScoped<IEmailService, GmailEmailService>();

        return services;
    }
}