using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.Billing.Get;

namespace DeLaSur.Api.Endpoints.Billing;

internal sealed class Get : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGroup(Tags.Billing)
            .MapGet("invoices", async (
                int? page, int? pageSize, string? search, DateTime? date, int? statusId,
                IQueryHandler<GetElectronicInvoicesQuery, DeLaSur.Application.Abstractions.Data.PagedResponse<ElectronicInvoiceListResponse>> handler,
                CancellationToken cancellationToken) =>
                (await handler.Handle(new(page ?? 1, pageSize ?? 10, search, date, statusId), cancellationToken)).Match(Results.Ok, CustomResults.Problem))
            .WithTags(Tags.Billing)
            .HasPermission(PermissionCodes.SalesManage);
    }
}
