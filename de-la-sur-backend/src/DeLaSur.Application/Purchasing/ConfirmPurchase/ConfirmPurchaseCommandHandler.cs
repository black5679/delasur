using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Purchasing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Purchasing.Confirm;

internal sealed class ConfirmPurchaseCommandHandler(IApplicationDbContext context)
    : ICommandHandler<ConfirmPurchaseCommand>
{
    public async Task<Result> Handle(ConfirmPurchaseCommand command, CancellationToken cancellationToken)
    {
        Purchase? purchase = await context.Purchases
            .SingleOrDefaultAsync(value => value.Id == command.PurchaseId, cancellationToken);

        if (purchase is null)
        {
            return Result.Failure(PurchaseErrors.NotFound(command.PurchaseId));
        }

        if (purchase.StatusId != 1)
        {
            return Result.Failure(PurchaseErrors.CannotConfirm(command.PurchaseId));
        }

        purchase.Confirm();
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
