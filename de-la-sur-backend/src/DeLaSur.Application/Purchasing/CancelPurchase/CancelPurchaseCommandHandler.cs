using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Purchasing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Purchasing.Cancel;

internal sealed class CancelPurchaseCommandHandler : ICommandHandler<CancelPurchaseCommand>
{
    private readonly IApplicationDbContext context;

    public CancelPurchaseCommandHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<Result> Handle(CancelPurchaseCommand command, CancellationToken cancellationToken)
    {
        Purchase? purchase = await context.Purchases
            .SingleOrDefaultAsync(x => x.Id == command.PurchaseId, cancellationToken);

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

        purchase.Cancel();
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
