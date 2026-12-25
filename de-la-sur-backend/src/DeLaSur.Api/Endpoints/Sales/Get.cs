using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.Sales.Get;

namespace DeLaSur.Api.Endpoints.Sales;

internal sealed class Get : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Sales).WithTags(Tags.Sales).RequireAuthorization(PermissionCodes.SalesManage);
        group.MapGet("", async (
                int? page, int? pageSize, string? search, DateTime? date, int? statusId,
                IQueryHandler<GetSalesQuery, DeLaSur.Application.Abstractions.Data.PagedResponse<SaleResponse>> handler,
                CancellationToken cancellationToken) =>
                (await handler.Handle(new(page ?? 1, pageSize ?? 10, search, date, statusId), cancellationToken)).Match(Results.Ok, CustomResults.Problem))
            .WithTags(Tags.Sales);
        group.MapGet("summary", async (IQueryHandler<GetSalesSummaryQuery, SalesSummaryResponse> handler, CancellationToken cancellationToken) =>
            (await handler.Handle(new(), cancellationToken)).Match(Results.Ok, CustomResults.Problem));
    }
}
