using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Purchasing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Purchasing.Register;

internal sealed class RegisterPurchaseCommandHandler : ICommandHandler<RegisterPurchaseCommand>
{
    private readonly IApplicationDbContext context;
    public RegisterPurchaseCommandHandler(IApplicationDbContext context)
    {
        this.context = context;
    }
    public async Task<Result> Handle(RegisterPurchaseCommand command, CancellationToken cancellationToken)
    {
        if (!await context.Suppliers.AnyAsync(x => x.Id == command.SupplierId && x.IsActive, cancellationToken))
        {
            return Result.Failure(PurchaseErrors.SupplierNotFound(command.SupplierId));
        }
        var purchase = new Purchase(command.SupplierId, command.PurchaseDate, command.DocumentType, command.DocumentNumber,
            command.Currency, command.ExchangeRate, command.PaymentTerm, command.DueDate, command.ExpectedDeliveryDate,
            "Pending", command.Notes, command.Discount, command.Tax, command.OtherCosts);
        foreach (RegisterPurchaseItemCommand itemCommand in command.Items)
        {
            purchase.AddItem(itemCommand.ItemId, itemCommand.Name, itemCommand.Length, itemCommand.Width,
                itemCommand.Height, itemCommand.Carat, itemCommand.Quantity, itemCommand.Price,
                itemCommand.MeasurementUnitId);

        }
        await context.Purchases.AddAsync(purchase, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
