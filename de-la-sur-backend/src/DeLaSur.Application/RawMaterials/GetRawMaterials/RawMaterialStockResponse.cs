namespace DeLaSur.Application.RawMaterials.Get;

public sealed record RawMaterialStockResponse(int VaultId, string VaultName, int Quantity,
    int ItemStockId, decimal Length, decimal Width, decimal Height, decimal Carat);
