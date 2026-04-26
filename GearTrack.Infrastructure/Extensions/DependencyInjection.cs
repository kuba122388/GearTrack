// Plik: src/StockSync.Infrastructure/DependencyInjection.cs
using GearTrack.Application.Common.Interfaces;
using GearTrack.Application.Common.Interfaces.Common;
using GearTrack.Infrastructure.Data;
using GearTrack.Infrastructure.Notifications;
using GearTrack.Infrastructure.Repositories;
using GearTrack.Infrastructure.Repositories.Parties;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql.EntityFrameworkCore.PostgreSQL;
using StockSync.Application.Common.Interfaces;
using StockSync.Infrastructure.Authentication;

namespace GearTrack.Infrastructure.Extensions;

public static class DependencyInjection
{
    // Słowo "this" przed IServiceCollection tworzy metodę rozszerzającą
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        // 1. Rejestrujemy PULOWANĄ fabrykę (dla Hot Chocolate)
        services.AddPooledDbContextFactory<AppDbContext>(options =>
            options.UseNpgsql(connectionString));

        // 2. Mapujemy IAppDbContext tak, aby brał instancję Z FABRYKI 
        // To jest najbezpieczniejszy sposób w GraphQL!
        // TODO to learn
        services.AddScoped<IAppDbContext>(sp =>
            sp.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext());


        services.AddHttpContextAccessor();
        services.AddScoped<ITenantProvider, TenantProvider>();
        services.AddScoped<IJwtProvider, JwtProvider>();
        services.AddScoped<IEmailService, GmailEmailService>();

        services.AddRepostiories(configuration);
        services.AddJwtProvider(configuration);

        return services;
    }

    public static IServiceCollection AddJwtProvider(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IJwtProvider, JwtProvider>();

        return services;
    }

    public static IServiceCollection AddRepostiories(this IServiceCollection services, IConfiguration configuration)
    {

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();

        return services;
    }


}