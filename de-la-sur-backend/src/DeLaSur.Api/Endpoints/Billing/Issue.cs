using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.Billing.Issue;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Billing;

internal sealed class Issue : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Billing);
        group.MapPost("invoices", async (
            IssueElectronicInvoiceCommand command,
            ICommandHandler<IssueElectronicInvoiceCommand, IssueElectronicInvoiceResponse> handler,
            CancellationToken cancellationToken) =>
        {
            Result<IssueElectronicInvoiceResponse> result = await handler.Handle(command, cancellationToken);

            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Billing)
        .HasPermission(PermissionCodes.BillingIssue);
    }
}
