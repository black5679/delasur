using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Purchasing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Purchasing.Update;

internal sealed class UpdatePurchaseCommandHandler : ICommandHandler<UpdatePurchaseCommand>
{
    private readonly IApplicationDbContext context;

    public UpdatePurchaseCommandHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<Result> Handle(UpdatePurchaseCommand command, CancellationToken cancellationToken)
    {
        Purchase? purchase = await context.Purchases
            .Include(p => p.Items)
            .SingleOrDefaultAsync(p => p.Id == command.PurchaseId, cancellationToken);

        if (purchase is null)
        {
            return Result.Failure(PurchaseErrors.NotFound(command.PurchaseId));
        }

        bool hasGoodsReceipts = await context.GoodsReceipts
            .AnyAsync(receipt => receipt.PurchaseId == command.PurchaseId, cancellationToken);

        if (hasGoodsReceipts)
        {
            return Result.Failure(PurchaseErrors.AlreadyReceived(command.PurchaseId));
        }

        if (!await context.Suppliers.AnyAsync(x => x.Id == command.SupplierId && x.IsActive, cancellationToken))
        {
            return Result.Failure(PurchaseErrors.SupplierNotFound(command.SupplierId));
        }
        purchase.UpdateCommercialData(command.SupplierId, command.PurchaseDate, command.DocumentType, command.DocumentNumber,
            command.Currency, command.ExchangeRate, command.PaymentTerm, command.DueDate, command.ExpectedDeliveryDate,
            command.Status, command.Notes, command.Discount, command.Tax, command.OtherCosts);

        purchase.ClearItems();

        foreach (UpdatePurchaseItemCommand item in command.Items)
        {
            purchase.AddItem(item.ItemId, item.Name, item.Length, item.Width, item.Height, item.Carat,
                item.Quantity, item.Price, item.MeasurementUnitId);
        }

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
