using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Manufacturing.Common;

namespace DeLaSur.Application.Manufacturing.Create;

public sealed record CreateManufacturingOrderCommand(
    int ProductId,
    int DestinationVaultId,
    int Quantity,
    string? Notes,
    List<ManufacturingMaterialInput> Materials) : ICommand<int>;
