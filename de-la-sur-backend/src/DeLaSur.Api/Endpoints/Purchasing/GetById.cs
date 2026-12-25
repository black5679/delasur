using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Purchasing.Get;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Purchasing;

internal sealed class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Purchasing);
        group.MapGet("{purchaseId:int}", async (
            int purchaseId,
            IQueryHandler<GetPurchaseByIdQuery, GetPurchaseByIdResponse> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetPurchaseByIdQuery(purchaseId);
            Result<GetPurchaseByIdResponse> result = await handler.Handle(query, cancellationToken);
            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Purchasing)
        .HasPermission(DeLaSur.Application.Authorization.PermissionCodes.PurchasingManage);
    }
}
