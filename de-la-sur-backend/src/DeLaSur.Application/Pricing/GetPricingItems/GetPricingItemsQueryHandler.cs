using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Pricing.Get;

internal sealed class GetPricingItemsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetPricingItemsQuery, IReadOnlyList<PricingItemResponse>>
{
    public async Task<Result<IReadOnlyList<PricingItemResponse>>> Handle(
        GetPricingItemsQuery query,
        CancellationToken cancellationToken)
    {
        PricingItemResponse[] items = await context.ItemStocks.AsNoTracking()
            .Where(stock => stock.Item!.IsActive && stock.Vault!.IsActive)
            .OrderBy(stock => stock.Name)
            .Select(stock => new PricingItemResponse(
                stock.Id,
                stock.Name,
                stock.Vault!.Name,
                stock.Stock,
                context.ItemStockPrices.Where(price => price.ItemStockId == stock.Id)
                    .Select(price => (decimal?)price.Amount).SingleOrDefault(),
                context.ItemStockPrices.Where(price => price.ItemStockId == stock.Id)
                    .Select(price => price.Currency).SingleOrDefault()))
            .ToArrayAsync(cancellationToken);

        return items;
    }
}
