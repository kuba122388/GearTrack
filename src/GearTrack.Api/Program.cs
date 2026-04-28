using GearTrack.Api.Extensions;
using GearTrack.Application.Extensions;
using GearTrack.Infrastructure.Data;
using GearTrack.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// 1. REJESTRACJA USŁUG (Dependency Injection)
// ============================================================

// Wywołujemy konfigurację bazy danych i Identity z warstwy Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// Wywołujemy konfigurację GraphQL i autoryzacji z Twoich rozszerzeń API
builder.Services.AddApplication(builder.Configuration);
builder.Services.AddApiServices(builder.Configuration);

var app = builder.Build();

// ============================================================
// 2. PIPELINE (Middleware - kolejność ma znaczenie!)
// ============================================================

// Te dwa middleware'y są niezbędne, żeby [Authorize] w GraphQL działało
app.UseAuthentication();
app.UseAuthorization();

// Mapujemy gotowe endpointy REST do logowania (/register, /login)

// Mapujemy endpoint GraphQL (/graphql)
app.MapGraphQL();

// 2. TUTAJ wstawiasz kod inicjalizacji
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();

        // Wykonujemy SQL konfiguracyjny (uprawnienia)
        var sql = @"
            ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO geartrack_app;
            ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT USAGE, SELECT ON SEQUENCES TO geartrack_app;
        ";
        context.Database.ExecuteSqlRaw(sql);

        Console.WriteLine("Uprawnienia PostgreSQL zostały pomyślnie skonfigurowane.");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Błąd podczas inicjalizacji bazy: {ex.Message}");
    }
}



app.Run();