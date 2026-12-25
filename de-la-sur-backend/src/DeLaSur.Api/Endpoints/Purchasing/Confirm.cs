using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Purchasing.Confirm;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Purchasing;

internal sealed class Confirm : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGroup(Tags.Purchasing)
            .MapPost("{purchaseId:int}/confirm", async (
                int purchaseId,
                ICommandHandler<ConfirmPurchaseCommand> handler,
                CancellationToken cancellationToken) =>
                (await handler.Handle(new ConfirmPurchaseCommand(purchaseId), cancellationToken))
                    .Match(Results.NoContent, CustomResults.Problem))
            .WithTags(Tags.Purchasing)
            .HasPermission(DeLaSur.Application.Authorization.PermissionCodes.PurchasingManage);
    }
}
