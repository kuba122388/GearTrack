using GearTrack.Api.GraphQL.Users.Mutations;
using GearTrack.Api.GraphQL.Users.Queries;
using HotChocolate.Execution.Configuration;

namespace GearTrack.Api.GraphQL.Users;

public static class AuthModule
{
    // Rozszerzamy IRequestExecutorBuilder - to serce konfiguracji GraphQL
    public static IRequestExecutorBuilder AddAuthModule(this IRequestExecutorBuilder builder)
    {
        return builder
            .AddTypeExtension<LoginUserMutation>();
        // specyficznie skonfigurować pola obiektu User.
    }
}