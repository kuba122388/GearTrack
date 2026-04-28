using GearTrack.Api.GraphQL;
using HotChocolate;
using HotChocolate.Execution;
using Microsoft.Extensions.DependencyInjection;
using Snapshooter.Xunit;
using System.Collections;

namespace GearTrack.Api.Tests;

public class ApiSchemaTests
{
    [Fact]
    public async Task Schema_Should_Match_Snapshot()
    {
        // 1. Konfigurujemy silnik dokładnie tak, jak w Program.cs
        var executor = await new ServiceCollection()
            .AddGraphQLServer()
            .AddQueryType<Query>() // Podaj swoje klasy
            .AddMutationType<Mutation>()
            .BuildRequestExecutorAsync();

        // 2. Pobieramy schemat jako tekst (SDL)
        var schema = executor.Schema.ToString();

        // 3. Snapshooter zapisze to do pliku i będzie pilnował zmian
        schema.MatchSnapshot();
    }

    [Fact]
    public async Task HealthCheck_Should_Return_Ok()
    {
        // Arrange
        var executor = await new ServiceCollection()
            .AddGraphQLServer()
            .AddQueryType<Query>()
            .BuildRequestExecutorAsync();

        // Act - wykonujemy zapytanie tekstowe
        var result = await executor.ExecuteAsync("{ healthCheck }");

        // Assert
        result.ToJson().MatchSnapshot();
    }


    [Fact]
    public async Task RegisterUser_Test()
    {
        // Arrange
        var services = new ServiceCollection();

        // Dodajemy GraphQL
        var executor  = await services.AddGraphQLServer()
                .AddMutationType<Mutation>()
                .BuildRequestExecutorAsync();

        // REJESTRUJEMY ATAKĘ (Mock) zamiast prawdziwej bazy/logiki
        // Dzięki temu test sprawdzi tylko czy GraphQL dobrze przesyła dane
        

        var query = @"
        mutation($email: String!, $pass: String!) {
            registerUser(input: { 
                email: $email, 
                password: $pass, 
                firstName: ""Jan"", 
                lastName: ""K"" 
            }) {
                isSuccess
                userId
            }
        }";

        // Act
        var result = await executor.ExecuteAsync(query, new Dictionary<string, object?>
        {
            ["email"] = "test@test.pl",
            ["pass"] = "Haslo123!"
        });

        // Assert
        result.ToJson().MatchSnapshot();
    }

}