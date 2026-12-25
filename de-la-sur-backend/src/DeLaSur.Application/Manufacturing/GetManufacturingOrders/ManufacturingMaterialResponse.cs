using DeLaSur.Domain.Manufacturing;

namespace DeLaSur.Application.Manufacturing.Get;

public sealed record ManufacturingMaterialResponse(
    int ItemStockId, int ItemId, string Name, string VaultName, int Quantity, int AvailableQuantity);
