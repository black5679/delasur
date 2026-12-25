using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Users.Store;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Store;

internal sealed class Authentication : IEndpoint
{
    public sealed record LoginRequest(string Email, string Password);

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("store/auth").WithTags("Store");
        group.MapPost("register", async (RegisterStoreAccountCommand request,
            ICommandHandler<RegisterStoreAccountCommand> handler, CancellationToken ct) =>
            AccountResult(await handler.Handle(request, ct))).AllowAnonymous().RequireRateLimiting("store-auth");
        group.MapPost("login", async (
            LoginRequest request,
            ICommandHandler<LoginStoreCustomerCommand, string> handler,
            CancellationToken cancellationToken) =>
        {
            Result<string> result = await handler.Handle(
                new LoginStoreCustomerCommand(request.Email, request.Password), cancellationToken);
            return result.IsSuccess
                ? Results.Ok(new { token = result.Value })
                : Results.Problem(
                    statusCode: StatusCodes.Status401Unauthorized,
                    title: "Credenciales inválidas",
                    detail: "El correo o la contraseña son incorrectos.");
        }).AllowAnonymous().RequireRateLimiting("store-auth");

        group.MapPost("forgot-password", async (ForgotStorePasswordCommand request,
            ICommandHandler<ForgotStorePasswordCommand> handler, CancellationToken ct) =>
            AccountResult(await handler.Handle(request, ct))).AllowAnonymous().RequireRateLimiting("store-auth");
        group.MapPost("verify-email", async (VerifyStoreEmailCommand request,
            ICommandHandler<VerifyStoreEmailCommand> handler, CancellationToken ct) =>
            AccountResult(await handler.Handle(request, ct))).AllowAnonymous().RequireRateLimiting("store-auth");
        group.MapPost("reset-password", async (ResetStorePasswordCommand request,
            ICommandHandler<ResetStorePasswordCommand> handler, CancellationToken ct) =>
            AccountResult(await handler.Handle(request, ct))).AllowAnonymous().RequireRateLimiting("store-auth");
    }

    private static IResult AccountResult(Result result)
    {
        if (result.IsSuccess)
        {
            return Results.NoContent();
        }
        if (result.Error.Code == "Store.InvalidPassword")
        {
            return Results.ValidationProblem(new Dictionary<string, string[]> { ["password"] = [result.Error.Description] });
        }
        if (result.Error.Code == "Store.InvalidToken")
        {
            return Results.BadRequest(new { detail = result.Error.Description });
        }
        return result.Error.Code == "Store.EmailUnavailable"
            ? Results.Problem(result.Error.Description, statusCode: StatusCodes.Status503ServiceUnavailable)
            : CustomResults.Problem(result);
    }
}
