using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.RawMaterials;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.RawMaterials.Get;

internal sealed class GetRawMaterialsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetRawMaterialsQuery, IReadOnlyList<RawMaterialResponse>>
{
    public async Task<Result<IReadOnlyList<RawMaterialResponse>>> Handle(
        GetRawMaterialsQuery query, CancellationToken cancellationToken)
    {
        List<ItemStock> stocks = await context.ItemStocks.AsNoTracking()
            .Include(stock => stock.Vault)
            .ToListAsync(cancellationToken);
        List<Gem> gems = await context.Gems.AsNoTracking()
            .Include(gem => gem.Item).Include(gem => gem.Clarity).Include(gem => gem.Color)
            .Include(gem => gem.Cut).Include(gem => gem.GemSubcategory)
            .ToListAsync(cancellationToken);
        List<Metal> metals = await context.Metals.AsNoTracking()
            .Include(metal => metal.Item).Include(metal => metal.Color)
            .Include(metal => metal.Purity).Include(metal => metal.MetalSubcategory)
            .ToListAsync(cancellationToken);

        List<RawMaterialResponse> response = [];
        response.AddRange(gems.Select(gem => CreateResponse(
            gem.Id, gem.ItemId, "Gem", gem.Item!, gem.GemSubcategory!.Name,
            gem.Color!.Name, $"{gem.Clarity!.Name} · {gem.Cut!.Name}", stocks)));
        response.AddRange(metals.Select(metal => CreateResponse(
            metal.Id, metal.ItemId, "Metal", metal.Item!, metal.MetalSubcategory!.Name,
            metal.Color!.Name, metal.Purity!.Name, stocks)));

        return response.OrderBy(material => material.Type).ThenBy(material => material.Name).ToList();
    }

    private static RawMaterialResponse CreateResponse(
        int id, int itemId, string type, Domain.Catalog.Item item, string classification,
        string color, string quality, IReadOnlyList<ItemStock> stocks)
    {
        var stockResponse = stocks.Where(stock => stock.ItemId == itemId)
            .Select(stock => new RawMaterialStockResponse(stock.VaultId, stock.Vault!.Name, stock.Stock,
                stock.Id, stock.Length, stock.Width, stock.Height, stock.Carat))
            .OrderBy(stock => stock.VaultName).ThenBy(stock => stock.Length).ThenBy(stock => stock.Width)
            .ThenBy(stock => stock.Height).ThenBy(stock => stock.Carat).ThenBy(stock => stock.ItemStockId).ToList();
        return new RawMaterialResponse(id, itemId, type, item.Name, item.Description, item.IsActive,
            classification, color, quality, stockResponse.Sum(stock => stock.Quantity), stockResponse);
    }
}
