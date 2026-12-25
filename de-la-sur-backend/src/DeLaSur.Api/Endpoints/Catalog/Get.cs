using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Catalog.Get;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Catalog;

internal sealed class Get : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Catalog).WithTags(Tags.Catalog);

        group.MapGet("", async (
            IQueryHandler<GetCatalogQuery, IReadOnlyList<GetCatalogResponse>> handler,
            CancellationToken cancellationToken) =>
            (await handler.Handle(new GetCatalogQuery(), cancellationToken))
                .Match(Results.Ok, CustomResults.Problem));

        group.MapGet("products", async (
            IQueryHandler<GetProductCatalogQuery, IReadOnlyList<GetCatalogResponse>> handler,
            CancellationToken cancellationToken) =>
            (await handler.Handle(new GetProductCatalogQuery(), cancellationToken))
                .Match(Results.Ok, CustomResults.Problem));

        group.MapGet("gems", async (
            IQueryHandler<GetGemCatalogQuery, IReadOnlyList<GetCatalogResponse>> handler,
            CancellationToken cancellationToken) =>
            (await handler.Handle(new GetGemCatalogQuery(), cancellationToken))
                .Match(Results.Ok, CustomResults.Problem));
    }
}