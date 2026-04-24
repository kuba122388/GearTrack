using GearTrack.Api.Extensions;
using GearTrack.Infrastructure.Extensions;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// 1. REJESTRACJA USŁUG (Dependency Injection)
// ============================================================

// Wywołujemy konfigurację bazy danych i Identity z warstwy Infrastructure
builder.Services.AddInfrastructure(builder.Configuration);

// Wywołujemy konfigurację GraphQL i autoryzacji z Twoich rozszerzeń API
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

app.Run();