using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.Purchasing.Get;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Purchasing;

internal sealed class GetStatuses : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Purchasing);
        group.MapGet("statuses", async (
            IQueryHandler<GetPurchaseStatusesQuery, IReadOnlyList<PurchaseStatusResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyList<PurchaseStatusResponse>> result =
                await handler.Handle(new GetPurchaseStatusesQuery(), cancellationToken);
            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Purchasing)
        .HasPermission(PermissionCodes.PurchasingManage);
    }
}