using DeLaSur.Application.Purchasing;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using DeLaSur.Domain.Purchasing;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Receiving.Get;

internal sealed class GetPendingPurchasesQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetPendingPurchasesQuery, IReadOnlyList<PendingPurchaseResponse>>
{
    public async Task<Result<IReadOnlyList<PendingPurchaseResponse>>> Handle(
        GetPendingPurchasesQuery query, CancellationToken cancellationToken)
    {
        List<Purchase> purchases = await context.Purchases.AsNoTracking()
            .Where(purchase => purchase.StatusId == 2)
            .Include(purchase => purchase.Supplier)
            .Include(purchase => purchase.Items).ThenInclude(item => item.MeasurementUnit)
            .OrderBy(purchase => purchase.PurchaseDate)
            .ToListAsync(cancellationToken);

        int[] purchaseIds = purchases.Select(purchase => purchase.Id).ToArray();
        List<DeLaSur.Domain.Receiving.GoodsReceipt> receipts = await context.GoodsReceipts.AsNoTracking()
            .Where(receipt => purchaseIds.Contains(receipt.PurchaseId))
            .Include(receipt => receipt.Items)
            .ToListAsync(cancellationToken);
        var receivedByItem = receipts
            .SelectMany(receipt => receipt.Items.Select(item => new
            {
                receipt.PurchaseId,
                Variant = ItemVariantKey.From(item),
                item.Quantity
            }))
            .GroupBy(item => (item.PurchaseId, item.Variant))
            .ToDictionary(group => group.Key, group => group.Sum(item => item.Quantity));

        IReadOnlyList<PendingPurchaseResponse> response = purchases
            .Select(purchase => new PendingPurchaseResponse(
                purchase.Id, purchase.Supplier!.Name, purchase.PurchaseDate,
                purchase.DocumentNumber, purchase.Currency,
                purchase.Items.Select(item =>
                {
                    int receivedQuantity = receivedByItem.GetValueOrDefault((purchase.Id, ItemVariantKey.From(item)));
                    return new PendingPurchaseItemResponse(item.ItemId, item.Name, item.Quantity,
                        receivedQuantity, item.Quantity - receivedQuantity, item.Price, item.Id,
                        item.Length, item.Width, item.Height, item.Carat, item.MeasurementUnit!.Symbol);
                }).Where(item => item.PendingQuantity > 0).ToList()))
            .Where(purchase => purchase.Items.Count > 0)
            .ToList();

        return Result.Success(response);
    }
}
