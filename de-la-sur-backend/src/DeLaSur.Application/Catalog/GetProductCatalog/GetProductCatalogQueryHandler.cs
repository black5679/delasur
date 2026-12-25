using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Catalog.Get;

internal sealed class GetProductCatalogQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetProductCatalogQuery, IReadOnlyList<GetCatalogResponse>>
{
    public async Task<Result<IReadOnlyList<GetCatalogResponse>>> Handle(
        GetProductCatalogQuery query,
        CancellationToken cancellationToken) =>
        await (
            from stock in context.ItemStocks.AsNoTracking()
            join item in context.Items.AsNoTracking() on stock.ItemId equals item.Id
            join product in context.Products.AsNoTracking() on item.Id equals product.ItemId
            join vault in context.Vaults.AsNoTracking() on stock.VaultId equals vault.Id
            join price in context.ItemStockPrices.AsNoTracking() on stock.Id equals price.ItemStockId
            where price.Amount > 0 && stock.Stock > 0 && product.IsActive && item.IsActive && vault.IsActive
            orderby stock.Name, stock.Id
            select new GetCatalogResponse(
                stock.Id, stock.ItemId, stock.Name, item.Description, stock.Stock,
                stock.VaultId, vault.Name, stock.Length, stock.Width, stock.Height,
                stock.Carat, price.Amount,
                price.Currency,
                context.ProductImages.Where(x => x.ProductId == product.Id)
                    .OrderByDescending(x => x.IsPrimary).ThenBy(x => x.SortOrder)
                    .Select(x => "/api/ProductImages/" + x.Id).FirstOrDefault()))
        .ToListAsync(cancellationToken);
}
