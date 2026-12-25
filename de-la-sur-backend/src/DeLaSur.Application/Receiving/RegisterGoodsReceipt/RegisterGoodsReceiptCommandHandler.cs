using DeLaSur.Application.Purchasing;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Inventory.RegisterOrUpdate;
using DeLaSur.Domain.Purchasing;
using DeLaSur.Domain.Receiving;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace DeLaSur.Application.Receiving.Register;

internal sealed class RegisterGoodsReceiptCommandHandler : ICommandHandler<RegisterGoodsReceiptCommand>
{
    private readonly IApplicationDbContext context;
    private readonly IDateTimeProvider dateTimeProvider;
    private readonly ICommandHandler<RegisterOrUpdateInventoryCommand> registerOrUpdateInventoryCommandHandler;
    public RegisterGoodsReceiptCommandHandler(IApplicationDbContext context, IDateTimeProvider dateTimeProvider, ICommandHandler<RegisterOrUpdateInventoryCommand> registerOrUpdateInventoryCommandHandler)
    {
        this.context = context;
        this.dateTimeProvider = dateTimeProvider;
        this.registerOrUpdateInventoryCommandHandler = registerOrUpdateInventoryCommandHandler;
    }
    public async Task<Result> Handle(RegisterGoodsReceiptCommand command, CancellationToken cancellationToken)
    {
        DateTime today = dateTimeProvider.UtcNow;
        var goodsReceipt = new GoodsReceipt(command.PurchaseId, today);
        await using IDbContextTransaction tx = await context.BeginTransactionAsync(cancellationToken);
        try
        {
            List<RegisterOrUpdateItemStockCommand> registerOrUpdateItemStocksCommand = [];
            Purchase? purchaseOrder = await context.Purchases
                .Include(x => x.Items)
                .SingleOrDefaultAsync(x => x.Id.Equals(command.PurchaseId), cancellationToken);

            if (purchaseOrder is null)
            {
                return Result.Failure(PurchaseErrors.NotFound(command.PurchaseId));
            }

            if (command.Items is null || command.Items.Count == 0)
            {
                return Result.Failure(GoodsReceiptErrors.InvalidRequest());
            }

            int[] vaultIds = command.Items.Select(item => item.VaultId).Distinct().ToArray();
            int existingVaultCount = await context.Vaults
                .CountAsync(vault => vaultIds.Contains(vault.Id) && vault.IsActive, cancellationToken);

            if (existingVaultCount != vaultIds.Length)
            {
                return Result.Failure(GoodsReceiptErrors.InvalidRequest());
            }

            // Resolve the exact purchase line; legacy clients may omit its ID only when unambiguous.
            List<(RegisterGoodsReceiptItemCommand Request, PurchaseItem Line)> resolvedItems = [];
            foreach (RegisterGoodsReceiptItemCommand itemCommand in command.Items)
            {
                PurchaseItem[] matches = purchaseOrder.Items.Where(item => item.ItemId == itemCommand.ItemId &&
                    (!itemCommand.PurchaseItemId.HasValue || item.Id == itemCommand.PurchaseItemId.Value)).ToArray();
                if (matches.Length != 1 || itemCommand.Quantity <= 0 || itemCommand.Price < 0)
                {
                    return Result.Failure(GoodsReceiptErrors.InvalidRequest());
                }
                resolvedItems.Add((itemCommand, matches[0]));
            }
            if (resolvedItems.Select(item => (item.Line.Id, item.Request.VaultId)).Distinct().Count() != resolvedItems.Count)
            {
                return Result.Failure(GoodsReceiptErrors.InvalidRequest());
            }

            List<GoodsReceiptItem> receivedItems = await context.GoodsReceipts
                .Where(receipt => receipt.PurchaseId == command.PurchaseId)
                .SelectMany(receipt => receipt.Items).ToListAsync(cancellationToken);
            var receivedByVariant = receivedItems.GroupBy(ItemVariantKey.From)
                .ToDictionary(group => group.Key, group => group.Sum(item => item.Quantity));
            var requestedByLine = resolvedItems.GroupBy(item => item.Line.Id)
                .ToDictionary(group => group.Key, group => group.Sum(item => item.Request.Quantity));

            foreach (PurchaseItem purchaseItem in resolvedItems.Select(item => item.Line).DistinctBy(item => item.Id))
            {
                if (receivedByVariant.GetValueOrDefault(ItemVariantKey.From(purchaseItem)) +
                    requestedByLine[purchaseItem.Id] > purchaseItem.Quantity)
                {
                    return Result.Failure(GoodsReceiptErrors.InvalidRequest());
                }
            }

            foreach ((RegisterGoodsReceiptItemCommand itemCommand, PurchaseItem purchaseItem) in resolvedItems)
            {
                goodsReceipt.AddItem(itemCommand.ItemId, purchaseItem.Name, purchaseItem.Length, purchaseItem.Width,
                    purchaseItem.Height, purchaseItem.Carat, itemCommand.Quantity, itemCommand.Price,
                    purchaseItem.MeasurementUnitId);
                var registerOrUpdateItemStockCommand = new RegisterOrUpdateItemStockCommand(itemCommand.ItemId, itemCommand.VaultId, purchaseItem.Name, purchaseItem.Length, purchaseItem.Width, purchaseItem.Height, purchaseItem.Carat, itemCommand.Quantity);
                registerOrUpdateItemStocksCommand.Add(registerOrUpdateItemStockCommand);
            }

            if (goodsReceipt.Items.Count == 0)
            {
                return Result.Failure(GoodsReceiptErrors.InvalidRequest());
            }

            var registerOrUpdateInventoryCommand = new RegisterOrUpdateInventoryCommand(registerOrUpdateItemStocksCommand);
            Result inventoryResult = await registerOrUpdateInventoryCommandHandler.Handle(registerOrUpdateInventoryCommand, cancellationToken);
            if (inventoryResult.IsFailure)
            {
                return inventoryResult;
            }

            bool purchaseIsFullyReceived = purchaseOrder.Items.All(purchaseItem =>
                receivedByVariant.GetValueOrDefault(ItemVariantKey.From(purchaseItem)) +
                requestedByLine.GetValueOrDefault(purchaseItem.Id) == purchaseItem.Quantity);
            if (purchaseIsFullyReceived)
            {
                purchaseOrder.MarkAsReceived();
            }

            await context.GoodsReceipts.AddAsync(goodsReceipt, cancellationToken);
            await context.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);
            return Result.Success();
        }
        catch
        {
            await tx.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
