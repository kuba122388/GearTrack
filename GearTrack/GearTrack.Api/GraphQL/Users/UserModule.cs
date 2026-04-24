using GearTrack.Api.GraphQL.Users.Mutations;
using GearTrack.Api.GraphQL.Users.Queries;
using HotChocolate.Execution.Configuration;

namespace GearTrack.Api.GraphQL.Users;

public static class UserModule
{
    // Rozszerzamy IRequestExecutorBuilder - to serce konfiguracji GraphQL
    public static IRequestExecutorBuilder AddUserModule(this IRequestExecutorBuilder builder)
    {
        return builder
            .AddTypeExtension<GetUserQuery>()
            .AddTypeExtension<CreateUserMutation>()
            .AddTypeExtension<RegisterUserMutation>();
        // Tutaj w przyszłości dodasz np. .AddType<UserType>() jeśli będziesz chciał 
        // specyficznie skonfigurować pola obiektu User.
    }
}