// Plik: src/StockSync.Infrastructure/DependencyInjection.cs
using GearTrack.Application.Features.Auth.Commands;
using GearTrack.Application.Features.Inventory.Queries;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GearTrack.Application.Extensions;

public static class DependencyInjection
{
    // Słowo "this" przed IServiceCollection tworzy metodę rozszerzającą
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {

        return services;
    }
}