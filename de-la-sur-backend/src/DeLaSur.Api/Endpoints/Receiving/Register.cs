using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Receiving.Register;
using DeLaSur.Application.Receiving.Get;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Receiving;

internal sealed class Register : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Receiving);
        group.MapGet("pending-purchases", async (
            IQueryHandler<GetPendingPurchasesQuery, IReadOnlyList<PendingPurchaseResponse>> handler,
            CancellationToken cancellationToken) =>
            (await handler.Handle(new(), cancellationToken)).Match(Results.Ok, CustomResults.Problem))
            .WithTags(Tags.Receiving)
            .HasPermission(DeLaSur.Application.Authorization.PermissionCodes.ReceivingRegister);
        group.MapPost("", async (
            RegisterGoodsReceiptCommand command,
            ICommandHandler<RegisterGoodsReceiptCommand> handler,
            CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Receiving)
        .HasPermission(DeLaSur.Application.Authorization.PermissionCodes.ReceivingRegister);
    }
}
