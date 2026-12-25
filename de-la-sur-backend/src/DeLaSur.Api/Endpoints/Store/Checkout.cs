using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Abstractions.Payments;
using DeLaSur.Application.Store;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Store;

internal sealed class Checkout : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("store/payments/status", (IStorePaymentGateway gateway, IStoreCheckoutSettings settings) => Results.Ok(new { enabled = gateway.Enabled, checkoutEnabled = gateway.Enabled || settings.BypassPaymentGateway, bypassPaymentGateway = settings.BypassPaymentGateway })).WithTags("Store");
        app.MapPost("store/checkout", async (CreateCheckoutCommand request,
            ICommandHandler<SubmitStoreCheckoutCommand, StoreCheckoutResponse> handler, CancellationToken ct) =>
        {
            Result<StoreCheckoutResponse> result = await handler.Handle(new(request), ct);
            if (result.IsSuccess)
            {
                return result.Value.Sale is { } sale
                    ? Results.Ok(new { status = "registered", sale.Id, sale.Total, sale.InvoiceId, sale.InvoiceStatus })
                    : Results.Ok(result.Value.Payment);
            }
            return result.Error.Code switch
            {
                "Store.PaymentsDisabled" or "Store.PaymentNotConfigured" => Results.Problem(result.Error.Description, statusCode: StatusCodes.Status503ServiceUnavailable),
                "Store.PaymentGatewayFailed" => Results.Problem(result.Error.Description, statusCode: StatusCodes.Status502BadGateway),
                "Store.Unauthorized" => Results.Unauthorized(),
                "Store.InvalidCheckout" => Results.ValidationProblem(new Dictionary<string, string[]> { ["checkout"] = [result.Error.Description] }),
                "Store.CartChanged" => Results.Conflict(new { detail = result.Error.Description }),
                _ => CustomResults.Problem(result)
            };
        }).WithTags("Store").RequireAuthorization().RequireRateLimiting("store-checkout");
        app.MapGet("store/checkout/{transactionId}", async (string transactionId,
            IQueryHandler<GetCheckoutStatusQuery, object> handler, CancellationToken ct) =>
            (await handler.Handle(new(transactionId), ct)).Match(Results.Ok, _ => Results.NotFound()))
            .WithTags("Store").RequireAuthorization();
    }
}
