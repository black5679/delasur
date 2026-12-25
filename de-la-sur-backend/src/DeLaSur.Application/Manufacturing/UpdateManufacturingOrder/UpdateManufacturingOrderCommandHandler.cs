using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Manufacturing.Common;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Manufacturing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Manufacturing.Update;

internal sealed class UpdateManufacturingOrderCommandHandler(IApplicationDbContext context)
    : ICommandHandler<UpdateManufacturingOrderCommand>
{
    public async Task<Result> Handle(
        UpdateManufacturingOrderCommand command, CancellationToken cancellationToken)
    {
        ManufacturingOrder? order = await context.ManufacturingOrders
            .Include(x => x.Materials)
            .SingleOrDefaultAsync(x => x.Id == command.Id, cancellationToken);

        if (order is null)
        {
            return Result.Failure(ManufacturingErrors.NotFound(command.Id));
        }

        if (order.Status != ManufacturingStatus.Pending)
        {
            return Result.Failure(ManufacturingErrors.InvalidState);
        }

        Result<List<ItemStock>> references = await ManufacturingReferences.Validate(
            context, command.ProductId, command.DestinationVaultId, command.Quantity,
            command.Materials, cancellationToken);

        if (references.IsFailure)
        {
            return references;
        }

        order.Update(command.ProductId, command.DestinationVaultId, command.Quantity, command.Notes);
        order.ReplaceMaterials(command.Materials.Select(line =>
            (line.ItemStockId, line.Quantity,
                references.Value.Single(stock => stock.Id == line.ItemStockId).Name)));
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
