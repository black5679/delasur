using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Authorization;
using DeLaSur.Application.Pricing.Set;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Pricing;

internal sealed class SetItemStockPrice : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup(Tags.Pricing);
        group.MapPut("item-stocks", async (
            SetItemStockPriceCommand command,
            ICommandHandler<SetItemStockPriceCommand, SetItemStockPriceResponse> handler,
            CancellationToken cancellationToken) =>
        {
            Result<SetItemStockPriceResponse> result = await handler.Handle(command, cancellationToken);
            return result.Match(Results.Ok, CustomResults.Problem);
        })
        .WithTags(Tags.Pricing)
        .HasPermission(PermissionCodes.PricingManage);
    }
}
