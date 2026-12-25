namespace DeLaSur.Application.Catalog.Get;

public sealed record GetCatalogResponse(
    int ItemStockId,
    int ItemId,
    string Name,
    string? Description,
    int AvailableQuantity,
    int VaultId,
    string VaultName,
    decimal Length,
    decimal Width,
    decimal Height,
    decimal Carat,
    decimal? Price,
    string? Currency,
    string? ImagePath);
