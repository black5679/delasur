using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.Billing.Get;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Billing;

internal sealed class GetById : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Billing);
        group.MapGet("invoices/{id:int}", async (
            int id,
            IQueryHandler<GetElectronicInvoiceByIdQuery, ElectronicInvoiceResponse> handler,
            CancellationToken cancellationToken) =>
        {
            Result<ElectronicInvoiceResponse> result = await handler.Handle(new GetElectronicInvoiceByIdQuery(id), cancellationToken);
            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Billing)
        .HasPermission(PermissionCodes.SalesManage);
    }
}

