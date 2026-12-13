using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using SideQuest.Modules.Identity.Application.Users;
using SideQuest.Modules.Identity.Domain.Users;

namespace SideQuest.Modules.Identity.Api;

public sealed record DevSignInRequest(
    string Provider,
    string ExternalId,
    string? Email,
    string? DisplayName);

public static class IdentityEndpoints
{
    /// <summary>
    /// DEVELOPMENT ONLY. Signs a user in WITHOUT verifying any token, so anyone could
    /// claim to be anyone. The host must map this only in the Development environment.
    /// It will be replaced by real Apple and Google token verification.
    /// </summary>
    public static IEndpointRouteBuilder MapDevSignInEndpoint(this IEndpointRouteBuilder app)
    {
        app.MapPost("/auth/dev-sign-in", async (
                DevSignInRequest request,
                RegisterUserHandler handler,
                CancellationToken cancellationToken) =>
            {
                if (!Enum.TryParse<AuthProvider>(request.Provider, ignoreCase: true, out var provider)
                    || !Enum.IsDefined(provider))
                {
                    return Results.BadRequest(new
                    {
                        code = "Auth.UnknownProvider",
                        description = "Provider must be Apple, Google or Email."
                    });
                }

                var result = await handler.HandleAsync(
                    new RegisterUserCommand(
                        provider,
                        request.ExternalId,
                        request.Email,
                        request.DisplayName),
                    cancellationToken);

                if (result.IsFailure)
                {
                    return Results.BadRequest(new
                    {
                        code = result.Error.Code,
                        description = result.Error.Description
                    });
                }

                return Results.Json(
                    result.Value,
                    statusCode: result.Value.IsNew
                        ? StatusCodes.Status201Created
                        : StatusCodes.Status200OK);
            })
            .WithName("DevSignIn");

        return app;
    }
}