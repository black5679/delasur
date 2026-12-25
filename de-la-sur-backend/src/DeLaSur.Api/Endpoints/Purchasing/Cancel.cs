using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Purchasing.Cancel;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Purchasing;

internal sealed class Cancel : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Purchasing);
        group.MapDelete("{purchaseId:int}", async (
            int purchaseId,
            ICommandHandler<CancelPurchaseCommand> handler,
            CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(new CancelPurchaseCommand(purchaseId), cancellationToken);
            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Purchasing)
        .HasPermission(DeLaSur.Application.Authorization.PermissionCodes.PurchasingManage);
    }
}
