// Plik: src/StockSync.Api/Extensions/ServiceCollectionExtensions.cs
using GearTrack.Api.GraphQL;
using GearTrack.Api.GraphQL.Users;
using GearTrack.Application.Features.Users.Commands;
using GearTrack.Domain.Common.Entities;
using GearTrack.Infrastructure.Data;
using HotChocolate.Execution.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;
// using StockSync.Api.GraphQL.Items; // (Tutaj dodaj using do swoich Queries w przyszłości)

namespace GearTrack.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApiServices(this IServiceCollection services,IConfiguration configuration)
    {
        // 1. Konfiguracja Identity (REST API Endpoints)
        // Dodajemy to tutaj, ponieważ to warstwa API odpowiada za komunikację HTTP

        services.AddDataProtection();

        services.AddApiAuthentication(configuration);

        // REJESTRACJA MEDIATR (To naprawia Twój błąd)
        // Musimy wskazać MediatR, gdzie ma szukać Handlerów. 
        // Najlepiej wskazać na dowolny typ z projektu Application.
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(RegisterUserCommand).Assembly);
        });

        services.AddIdentityCore<User>(options =>
        {
            // Tutaj możesz dostosować wymagania co do haseł
            options.Password.RequireDigit = false;
            options.Password.RequiredLength = 0;
            options.Password.RequireNonAlphanumeric = false;
        })
     .AddEntityFrameworkStores<AppDbContext>() // To jest konieczne, żeby UserManager widział bazę
     .AddDefaultTokenProviders();


        // 2. Podstawowa autoryzacja .NET
        services.AddAuthorization();

        // 3. Konfiguracja Hot Chocolate (GraphQL)
        services
            .AddGraphQLServer()
            .AddQueryType<Query>()
            .AddMutationType<Mutation>()
            .AddAuthorization()
            .AddAppModules()   
            .AddProjections() 
            .AddFiltering()
            .AddSorting();



        return services;
    }

    public static IServiceCollection AddApiAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = configuration["Jwt:Issuer"],
                ValidAudience = configuration["Jwt:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(configuration["Jwt:Secret"]!))
            };
        });

        return services;
    }




    // Class where user modules are added
    public static IRequestExecutorBuilder AddAppModules(this IRequestExecutorBuilder builder)
    {
        return builder
            .AddAuthModule()
            .AddUserModule();
    }

}