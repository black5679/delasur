using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Manufacturing;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Manufacturing.Common;

internal static class ManufacturingReferences
{
    public static async Task<Result<List<ItemStock>>> Validate(
        IApplicationDbContext context,
        int productId,
        int vaultId,
        int quantity,
        List<ManufacturingMaterialInput> materials,
        CancellationToken cancellationToken)
    {
        Product? product = await context.Products.AsNoTracking()
            .Include(x => x.Materials)
            .SingleOrDefaultAsync(
                x => x.Id == productId && x.IsActive && x.Item!.IsActive,
                cancellationToken);
        if (product is null)
        {
            return Result.Failure<List<ItemStock>>(ManufacturingErrors.InvalidProduct);
        }

        Vault? destinationVault = await context.Vaults.AsNoTracking()
            .Include(x => x.VaultType)
            .SingleOrDefaultAsync(x => x.Id == vaultId && x.IsActive, cancellationToken);
        if (destinationVault is null)
        {
            return Result.Failure<List<ItemStock>>(ManufacturingErrors.InvalidVault);
        }
        if (destinationVault.VaultType?.Code != "FINISHED")
        {
            return Result.Failure<List<ItemStock>>(ManufacturingErrors.InvalidDestinationVault);
        }

        int[] ids = materials.Select(x => x.ItemStockId).ToArray();
        int[] rawItemIds = await context.Gems.Select(x => x.ItemId)
            .Union(context.Metals.Select(x => x.ItemId))
            .ToArrayAsync(cancellationToken);
        List<ItemStock> stocks = await context.ItemStocks.Include(x => x.Vault)
            .Where(x => ids.Contains(x.Id) && rawItemIds.Contains(x.ItemId) && x.Vault!.IsActive)
            .ToListAsync(cancellationToken);

        if (stocks.Count != ids.Length)
        {
            return Result.Failure<List<ItemStock>>(ManufacturingErrors.InvalidMaterials);
        }
        ManufacturingMaterialInput? insufficientMaterial = materials.FirstOrDefault(material =>
            stocks.Single(stock => stock.Id == material.ItemStockId).Stock < material.Quantity);
        if (insufficientMaterial is not null)
        {
            return Result.Failure<List<ItemStock>>(
                ManufacturingErrors.InsufficientStock(insufficientMaterial.ItemStockId));
        }

        var requestedByItem = materials
            .Join(stocks, material => material.ItemStockId, stock => stock.Id,
                (material, stock) => new { stock.ItemId, material.Quantity })
            .GroupBy(x => x.ItemId)
            .ToDictionary(group => group.Key, group => group.Sum(x => x.Quantity));
        var recipeByItem = product.Materials
            .GroupBy(x => x.ItemId)
            .ToDictionary(group => group.Key, group => group.Sum(x => x.Quantity) * quantity);

        return requestedByItem.Count == recipeByItem.Count &&
               requestedByItem.All(x => recipeByItem.GetValueOrDefault(x.Key) == x.Value)
            ? stocks
            : Result.Failure<List<ItemStock>>(ManufacturingErrors.RecipeMismatch);
    }
}
