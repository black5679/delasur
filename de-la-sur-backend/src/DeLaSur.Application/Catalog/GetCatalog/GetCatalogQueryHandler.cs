using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Catalog.Get;

internal sealed class GetCatalogQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetCatalogQuery, IReadOnlyList<GetCatalogResponse>>
{
    public async Task<Result<IReadOnlyList<GetCatalogResponse>>> Handle(
        GetCatalogQuery query,
        CancellationToken cancellationToken)
    {
        List<GetCatalogResponse> items = await (
            from stock in context.ItemStocks.AsNoTracking()
            join item in context.Items.AsNoTracking() on stock.ItemId equals item.Id
            join vault in context.Vaults.AsNoTracking() on stock.VaultId equals vault.Id
            join price in context.ItemStockPrices.AsNoTracking() on stock.Id equals price.ItemStockId
            where price.Amount > 0 && stock.Stock > 0 && item.IsActive && vault.IsActive
            orderby stock.Name, stock.Id
            select new GetCatalogResponse(
                stock.Id,
                stock.ItemId,
                stock.Name,
                item.Description,
                stock.Stock,
                stock.VaultId,
                vault.Name,
                stock.Length,
                stock.Width,
                stock.Height,
                stock.Carat,
                price.Amount,
                price.Currency,
                null))
            .ToListAsync(cancellationToken);

        return items;
    }
}
