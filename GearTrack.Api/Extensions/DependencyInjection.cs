// Plik: src/StockSync.Api/Extensions/ServiceCollectionExtensions.cs
using GearTrack.Domain.Entities;
using GearTrack.Infrastructure.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StockSync.Api.GraphQL;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
// using StockSync.Api.GraphQL.Items; // (Tutaj dodaj using do swoich Queries w przyszłości)

namespace GearTrack.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        // 1. Konfiguracja Identity (REST API Endpoints)
        // Dodajemy to tutaj, ponieważ to warstwa API odpowiada za komunikację HTTP
        services.AddIdentityCore<User>(options =>
        {
            // Tutaj możesz dostosować wymagania co do haseł
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 8;
            options.Password.RequireNonAlphanumeric = true;
        })
     .AddEntityFrameworkStores<AppDbContext>() // To jest konieczne, żeby UserManager widział bazę
     .AddDefaultTokenProviders();

        // 2. Podstawowa autoryzacja .NET
        services.AddAuthorization();

        // 3. Konfiguracja Hot Chocolate (GraphQL)
        services
            .AddGraphQLServer()
            .AddQueryType<Query>()
            .AddAuthorization()
            .AddProjections() // To jest kluczowe
            .AddFiltering()
            .AddSorting();

        return services;
    }
}