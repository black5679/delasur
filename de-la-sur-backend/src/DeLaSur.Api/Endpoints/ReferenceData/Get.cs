using DeLaSur.Api.Infrastructure;
using DeLaSur.Api.Extensions;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.ReferenceData;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.ReferenceData;

internal sealed class Get : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("ReferenceData", async (IQueryHandler<GetReferenceDataQuery, ReferenceDataResponse> handler,
            CancellationToken cancellationToken) =>
            (await handler.Handle(new GetReferenceDataQuery(), cancellationToken)).Match(Results.Ok, CustomResults.Problem))
            .WithTags("ReferenceData");
    }
}
