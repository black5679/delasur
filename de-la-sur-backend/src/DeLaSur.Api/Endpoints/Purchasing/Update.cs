using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Purchasing.Update;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Purchasing;

internal sealed class Update : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Purchasing);
        group.MapPut("{purchaseId:int}", async (
            int purchaseId,
            UpdatePurchaseCommand command,
            ICommandHandler<UpdatePurchaseCommand> handler,
            CancellationToken cancellationToken) =>
        {
            if (command.PurchaseId != purchaseId)
            {
                return Results.BadRequest(new { Message = "PurchaseId mismatch between route and payload." });
            }

            Result result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.NoContent, CustomResults.Problem);
        })
        .WithTags(Tags.Purchasing)
        .HasPermission(DeLaSur.Application.Authorization.PermissionCodes.PurchasingManage);
    }
}
