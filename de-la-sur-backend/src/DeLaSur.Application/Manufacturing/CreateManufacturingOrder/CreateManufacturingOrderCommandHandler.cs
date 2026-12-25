using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Manufacturing.Common;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Manufacturing;
using DeLaSur.SharedKernel;

namespace DeLaSur.Application.Manufacturing.Create;

internal sealed class CreateManufacturingOrderCommandHandler(IApplicationDbContext context)
    : ICommandHandler<CreateManufacturingOrderCommand, int>
{
    public async Task<Result<int>> Handle(
        CreateManufacturingOrderCommand command, CancellationToken cancellationToken)
    {
        Result<List<ItemStock>> references = await ManufacturingReferences.Validate(
            context, command.ProductId, command.DestinationVaultId, command.Quantity,
            command.Materials, cancellationToken);

        if (references.IsFailure)
        {
            return Result.Failure<int>(references.Error);
        }

        var order = new ManufacturingOrder(
            command.ProductId, command.DestinationVaultId, command.Quantity, command.Notes);
        order.ReplaceMaterials(command.Materials.Select(line =>
            (line.ItemStockId, line.Quantity,
                references.Value.Single(stock => stock.Id == line.ItemStockId).Name)));
        context.ManufacturingOrders.Add(order);
        await context.SaveChangesAsync(cancellationToken);
        return order.Id;
    }
}
