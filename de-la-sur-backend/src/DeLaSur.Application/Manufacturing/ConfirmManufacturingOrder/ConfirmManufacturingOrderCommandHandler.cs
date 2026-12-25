using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Manufacturing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace DeLaSur.Application.Manufacturing.Confirm;

internal sealed class ConfirmManufacturingOrderCommandHandler(
    IApplicationDbContext context,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<ConfirmManufacturingOrderCommand>
{
    public async Task<Result> Handle(
        ConfirmManufacturingOrderCommand command, CancellationToken cancellationToken)
    {
        ManufacturingOrder? order = await context.ManufacturingOrders
            .Include(x => x.Materials)
            .Include(x => x.Product).ThenInclude(x => x!.Item)
            .SingleOrDefaultAsync(x => x.Id == command.Id, cancellationToken);

        if (order is null)
        {
            return Result.Failure(ManufacturingErrors.NotFound(command.Id));
        }

        if (order.Status != ManufacturingStatus.Pending)
        {
            return Result.Failure(ManufacturingErrors.InvalidState);
        }

        int[] stockIds = order.Materials.Select(x => x.ItemStockId).ToArray();
        List<ItemStock> stocks = await context.ItemStocks
            .Where(x => stockIds.Contains(x.Id))
            .ToListAsync(cancellationToken);

        foreach (ManufacturingMaterial material in order.Materials)
        {
            ItemStock? stock = stocks.SingleOrDefault(x => x.Id == material.ItemStockId);
            if (stock is null || stock.Stock < material.Quantity)
            {
                return Result.Failure(ManufacturingErrors.InsufficientStock(material.ItemStockId));
            }
        }

        await using IDbContextTransaction transaction = await context.BeginTransactionAsync(cancellationToken);
        try
        {
            foreach (ManufacturingMaterial material in order.Materials)
            {
                stocks.Single(x => x.Id == material.ItemStockId).Update(-material.Quantity);
            }

            ItemStock? output = await context.ItemStocks.SingleOrDefaultAsync(
                x => x.ItemId == order.Product!.ItemId && x.VaultId == order.DestinationVaultId,
                cancellationToken);
            if (output is null)
            {
                context.ItemStocks.Add(new ItemStock(
                    order.Product!.ItemId, order.DestinationVaultId, order.Product.Item!.Name,
                    0, 0, 0, 0, order.Quantity));
            }
            else
            {
                output.Update(order.Quantity);
            }

            order.Confirm(dateTimeProvider.UtcNow);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
