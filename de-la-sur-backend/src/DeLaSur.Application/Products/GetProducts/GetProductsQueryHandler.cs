using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Products;

internal sealed class GetProductsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetProductsQuery, IReadOnlyList<ProductResponse>>
{
    public async Task<Result<IReadOnlyList<ProductResponse>>> Handle(
        GetProductsQuery query, CancellationToken cancellationToken)
    {
        List<Product> products = await context.Products.AsNoTracking()
            .Include(x => x.Item)
            .Include(x => x.ProductType)
            .Include(x => x.Images)
            .Include(x => x.Materials).ThenInclude(x => x.Item)
            .Include(x => x.Materials).ThenInclude(x => x.SlotType)
            .OrderBy(x => x.Item!.Name)
            .ToListAsync(cancellationToken);
        int[] itemIds = products.Select(x => x.ItemId).ToArray();
        Dictionary<int, int> stock = await context.ItemStocks.AsNoTracking()
            .Where(x => itemIds.Contains(x.ItemId))
            .GroupBy(x => x.ItemId)
            .ToDictionaryAsync(x => x.Key, x => x.Sum(value => value.Stock), cancellationToken);
        return products.Select(x => ProductMapper.Map(x, stock.GetValueOrDefault(x.ItemId))).ToList();
    }
}
