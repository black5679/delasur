using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Dashboard;

namespace DeLaSur.Api.Endpoints.Dashboard;

internal sealed class DashboardEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("Dashboard", async (IQueryHandler<GetDashboardQuery, DashboardResponse> handler, CancellationToken cancellationToken) =>
            (await handler.Handle(new(), cancellationToken)).Match(Results.Ok, CustomResults.Problem))
            .WithTags("Dashboard")
            .RequireAuthorization();
    }
}
