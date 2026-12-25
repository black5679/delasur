using DeLaSur.Domain.Manufacturing;

namespace DeLaSur.Application.Manufacturing.Get;

public sealed record ManufacturingOrderResponse(
    int Id, int ProductId, string ProductName, int DestinationVaultId, string DestinationVaultName,
    int Quantity, string Status, string? Notes, DateTime CreatedAt, DateTime? ConfirmedAt,
    IReadOnlyCollection<ManufacturingMaterialResponse> Materials);
