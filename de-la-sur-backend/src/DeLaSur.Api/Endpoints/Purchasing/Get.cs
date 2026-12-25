using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Purchasing.Get;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Purchasing;

internal sealed class Get : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Purchasing);
        group.MapGet("", async (
            int? page, int? pageSize, string? search, DateTime? dateFrom, DateTime? dateTo, string? status,
            IQueryHandler<GetPurchaseQuery, DeLaSur.Application.Abstractions.Data.PagedResponse<GetPurchaseResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            var query = new GetPurchaseQuery(page ?? 1, pageSize ?? 10, search, dateFrom, dateTo, status);
            Result<DeLaSur.Application.Abstractions.Data.PagedResponse<GetPurchaseResponse>> result = await handler.Handle(query, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Purchasing)
        .HasPermission(DeLaSur.Application.Authorization.PermissionCodes.PurchasingManage);
    }
}
