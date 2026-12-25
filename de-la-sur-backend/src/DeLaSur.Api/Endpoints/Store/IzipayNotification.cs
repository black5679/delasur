using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Store;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Store;

internal sealed class IzipayNotification : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("store/payments/izipay/notification", async (ConfirmStorePaymentCommand request,
            ICommandHandler<ConfirmStorePaymentCommand, PaymentNotificationResponse> handler, CancellationToken ct) =>
        {
            Result<PaymentNotificationResponse> result = await handler.Handle(request, ct);
            if (result.IsSuccess)
            {
                return Results.Ok(result.Value);
            }
            return result.Error.Type switch
            {
                ErrorType.NotFound => Results.NotFound(),
                ErrorType.Conflict => Results.Conflict(new { error = result.Error.Description }),
                _ => Results.BadRequest(new { error = result.Error.Description })
            };
        }).WithTags("Store");
    }
}
