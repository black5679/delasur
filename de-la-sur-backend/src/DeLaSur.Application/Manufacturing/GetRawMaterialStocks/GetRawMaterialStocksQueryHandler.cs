using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Manufacturing.GetMaterials;

internal sealed class GetRawMaterialStocksQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetRawMaterialStocksQuery, IReadOnlyList<RawMaterialStockResponse>>
{
    public async Task<Result<IReadOnlyList<RawMaterialStockResponse>>> Handle(
        GetRawMaterialStocksQuery query, CancellationToken cancellationToken)
    {
        int[] rawItemIds = await context.Gems.Select(x => x.ItemId)
            .Union(context.Metals.Select(x => x.ItemId))
            .ToArrayAsync(cancellationToken);

        return await context.ItemStocks.AsNoTracking()
            .Where(x => rawItemIds.Contains(x.ItemId) && x.Stock > 0 && x.Vault!.IsActive)
            .OrderBy(x => x.Name)
            .Select(x => new RawMaterialStockResponse(x.Id, x.ItemId, x.Name, x.Vault!.Name,
                x.Stock, x.Length, x.Width, x.Height, x.Carat))
            .ToListAsync(cancellationToken);
    }
}
