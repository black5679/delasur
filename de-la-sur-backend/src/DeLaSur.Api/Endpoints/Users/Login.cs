using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Users.Login;
using DeLaSur.SharedKernel;
using DeLaSur.Api.Extensions;

namespace DeLaSur.Api.Endpoints.Users;

internal sealed class Login : IEndpoint
{
    private const string RefreshTokenCookie = "de_la_sur_refresh";
    private const string RememberSessionCookie = "de_la_sur_remember";
    public sealed record Request(string Email, string Password, bool RememberMe = false);
    public sealed record Response(string AccessToken);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("users/login", async (
            Request request,
            ICommandHandler<LoginUserCommand, AuthenticationResult> handler,
            HttpContext httpContext,
            CancellationToken cancellationToken) =>
        {
            var command = new LoginUserCommand(request.Email, request.Password);
            Result<AuthenticationResult> result = await handler.Handle(command, cancellationToken);

            if (result.IsSuccess)
            {
                AppendRefreshCookie(httpContext, result.Value.RefreshToken, result.Value.RefreshTokenExpiresAt, request.RememberMe);
            }

            return result.IsSuccess
                ? Results.Ok(new Response(result.Value.AccessToken))
                : Results.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Credenciales invalidas",
                    detail: "El correo o la contrasena son incorrectos.");
        })
        .WithTags(Tags.Users);

        app.MapPost("users/refresh", async (
            ICommandHandler<RefreshSessionCommand, AuthenticationResult> handler,
            HttpContext httpContext,
            CancellationToken cancellationToken) =>
        {
            if (!httpContext.Request.Cookies.TryGetValue(RefreshTokenCookie, out string? refreshToken))
            {
                return Results.Unauthorized();
            }

            Result<AuthenticationResult> result = await handler.Handle(
                new RefreshSessionCommand(refreshToken), cancellationToken);
            if (result.IsFailure)
            {
                DeleteRefreshCookie(httpContext);
                return Results.Unauthorized();
            }

            bool rememberMe = httpContext.Request.Cookies.ContainsKey(RememberSessionCookie);
            AppendRefreshCookie(httpContext, result.Value.RefreshToken, result.Value.RefreshTokenExpiresAt, rememberMe);
            return Results.Ok(new Response(result.Value.AccessToken));
        }).WithTags(Tags.Users);

        app.MapPost("users/logout", async (
            ICommandHandler<RevokeSessionCommand> handler,
            HttpContext httpContext,
            CancellationToken cancellationToken) =>
        {
            if (httpContext.Request.Cookies.TryGetValue(RefreshTokenCookie, out string? refreshToken))
            {
                await handler.Handle(new RevokeSessionCommand(refreshToken), cancellationToken);
            }

            DeleteRefreshCookie(httpContext);
            return Results.NoContent();
        }).WithTags(Tags.Users);
    }

    private static void AppendRefreshCookie(
        HttpContext context,
        string refreshToken,
        DateTime expiresAt,
        bool rememberMe)
    {
        var options = new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/api/users"
        };

        if (rememberMe)
        {
            options.Expires = new DateTimeOffset(expiresAt);
        }

        context.Response.Cookies.Append(RefreshTokenCookie, refreshToken, options);

        if (rememberMe)
        {
            context.Response.Cookies.Append(RememberSessionCookie, "1", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Path = "/api/users",
                Expires = new DateTimeOffset(expiresAt)
            });
        }
        else
        {
            context.Response.Cookies.Delete(RememberSessionCookie, options);
        }
    }

    private static void DeleteRefreshCookie(HttpContext context)
    {
        context.Response.Cookies.Delete(RefreshTokenCookie, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/api/users"
        });
        context.Response.Cookies.Delete(RememberSessionCookie, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/api/users"
        });
    }
}
