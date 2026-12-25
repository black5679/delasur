using System.Linq;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Purchasing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Purchasing.Get;

internal sealed class GetPurchaseByIdQueryHandler : IQueryHandler<GetPurchaseByIdQuery, GetPurchaseByIdResponse>
{
    private readonly IApplicationDbContext context;

    public GetPurchaseByIdQueryHandler(IApplicationDbContext context)
    {
        this.context = context;
    }

    public async Task<Result<GetPurchaseByIdResponse>> Handle(GetPurchaseByIdQuery query, CancellationToken cancellationToken)
    {
        Purchase? purchase = await context.Purchases
            .AsNoTracking()
            .Include(x => x.Items)
            .Include(x => x.Supplier)
            .SingleOrDefaultAsync(x => x.Id == query.PurchaseId, cancellationToken);

        if (purchase is null)
        {
            return Result.Failure<GetPurchaseByIdResponse>(PurchaseErrors.NotFound(query.PurchaseId));
        }

        var response = new GetPurchaseByIdResponse(
            purchase.Id,
            purchase.SupplierId,
            purchase.Supplier!.Name,
            purchase.PurchaseDate,
            purchase.DocumentType,
            purchase.DocumentNumber,
            purchase.Currency,
            purchase.ExchangeRate,
            purchase.PaymentTerm,
            purchase.DueDate,
            purchase.ExpectedDeliveryDate,
            purchase.Status,
            purchase.Notes,
            purchase.Subtotal,
            purchase.Discount,
            purchase.Tax,
            purchase.OtherCosts,
            purchase.Total,
            purchase.Items.Select(item => new PurchaseItemResponse(
                item.ItemId,
                item.Name,
                item.Length,
                item.Width,
                item.Height,
                item.Carat,
                item.Quantity,
                item.Price,
                item.Subtotal,
                item.MeasurementUnitId
            )).ToList()
        );

        return response;
    }
}
