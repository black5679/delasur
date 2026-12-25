using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Domain.Products;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Products;

internal static class ProductValidation
{
    public static ProductRecipeSlotValue ToValue(ProductMaterialInput input) =>
        new(
            input.ItemId, input.Quantity, input.SlotTypeId, input.SlotName,
            input.EstimatedWeight, input.WeightUnit, input.WastePercentage,
            input.IsRequired, input.Position, input.Shape, input.Length, input.Width);

    public static async Task<bool> AreRawMaterials(
        IApplicationDbContext context,
        IEnumerable<ProductMaterialInput> materials,
        CancellationToken cancellationToken)
    {
        ProductMaterialInput[] recipe = materials.ToArray();
        int[] ids = recipe.Select(x => x.ItemId).Distinct().ToArray();
        if (ids.Length == 0 || recipe.Any(x => x.SlotTypeId <= 0))
        {
            return false;
        }

        int[] gemIds = await context.Gems.Where(x => ids.Contains(x.ItemId))
            .Select(x => x.ItemId).ToArrayAsync(cancellationToken);
        int[] metalIds = await context.Metals.Where(x => ids.Contains(x.ItemId))
            .Select(x => x.ItemId).ToArrayAsync(cancellationToken);
        int[] slotTypeIds = recipe.Select(x => x.SlotTypeId).Distinct().ToArray();
        Dictionary<int, string> slotTypes = await context.SlotTypes.AsNoTracking()
            .Where(x => slotTypeIds.Contains(x.Id) && x.IsActive)
            .ToDictionaryAsync(x => x.Id, x => x.MaterialType, cancellationToken);

        return gemIds.Length + metalIds.Length == ids.Length &&
               slotTypes.Count == slotTypeIds.Length &&
               recipe.All(x => slotTypes[x.SlotTypeId] == "Metal"
                   ? metalIds.Contains(x.ItemId) && x.WeightUnit == "Gram"
                   : gemIds.Contains(x.ItemId) && x.WeightUnit == "Carat");
    }

    public static async Task<bool> MatchesConfiguration(
        IApplicationDbContext context,
        int productTypeId,
        string configuration,
        IEnumerable<ProductMaterialInput> materials,
        CancellationToken cancellationToken)
    {
        ProductMaterialInput[] recipe = materials.ToArray();
        int[] slotIds = recipe.Select(x => x.SlotTypeId).Distinct().ToArray();
        Dictionary<int, (string Code, string MaterialType)> slots =
            await context.SlotTypes.AsNoTracking()
                .Where(x => slotIds.Contains(x.Id))
                .ToDictionaryAsync(
                    x => x.Id,
                    x => ValueTuple.Create(x.Code, x.MaterialType),
                    cancellationToken);
        bool isRing = await context.ProductTypes.AsNoTracking()
            .AnyAsync(x => x.Id == productTypeId && x.Code == "ANILLO", cancellationToken);
        if (isRing && !recipe.Any(x =>
            slots.TryGetValue(
                x.SlotTypeId,
                out (string Code, string MaterialType) slot) &&
            slot.MaterialType == "Metal"))
        {
            return false;
        }

        bool hasCenter = recipe.Any(x =>
            slots.TryGetValue(
                x.SlotTypeId,
                out (string Code, string MaterialType) slot) &&
            slot.Code == "CENTER_GEM");
        bool hasSides = recipe.Any(x =>
            slots.TryGetValue(
                x.SlotTypeId,
                out (string Code, string MaterialType) slot) &&
            slot.Code is "SIDE_GEMS" or "GEMS");
        bool hasAnyGem = recipe.Any(x =>
            slots.TryGetValue(
                x.SlotTypeId,
                out (string Code, string MaterialType) slot) &&
            slot.MaterialType == "Gem");

        return configuration switch
        {
            "None" => !hasAnyGem,
            "Center" => hasCenter && !hasSides,
            "Sides" => hasSides && !hasCenter,
            "CenterAndSides" => hasCenter && hasSides,
            "Custom" => true,
            _ => false,
        };
    }
}
