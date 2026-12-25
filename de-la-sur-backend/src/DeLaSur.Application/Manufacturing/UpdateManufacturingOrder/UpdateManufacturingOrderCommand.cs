using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Manufacturing.Common;

namespace DeLaSur.Application.Manufacturing.Update;

public sealed record UpdateManufacturingOrderCommand(
    int Id,
    int ProductId,
    int DestinationVaultId,
    int Quantity,
    string? Notes,
    List<ManufacturingMaterialInput> Materials) : ICommand;
