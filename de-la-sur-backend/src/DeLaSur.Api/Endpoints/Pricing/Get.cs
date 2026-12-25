using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.Pricing.Get;

namespace DeLaSur.Api.Endpoints.Pricing;

internal sealed class Get : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGroup(Tags.Pricing)
            .MapGet("item-stocks", async (
                IQueryHandler<GetPricingItemsQuery, IReadOnlyList<PricingItemResponse>> handler,
                CancellationToken cancellationToken) =>
                (await handler.Handle(new(), cancellationToken)).Match(Results.Ok, CustomResults.Problem))
            .WithTags(Tags.Pricing)
            .HasPermission(PermissionCodes.SalesManage);
    }
}
