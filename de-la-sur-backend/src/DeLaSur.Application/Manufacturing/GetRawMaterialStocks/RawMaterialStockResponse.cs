namespace DeLaSur.Application.Manufacturing.GetMaterials;

public sealed record RawMaterialStockResponse(
    int ItemStockId, int ItemId, string Name, string VaultName, int AvailableQuantity,
    decimal Length, decimal Width, decimal Height, decimal Carat);
