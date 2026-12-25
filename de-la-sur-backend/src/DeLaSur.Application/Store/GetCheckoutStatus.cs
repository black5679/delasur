using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Sales;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Store;

public sealed record GetCheckoutStatusQuery(string TransactionId) : IQuery<object>;
internal sealed class GetCheckoutStatusQueryHandler(IApplicationDbContext context, IUserContext userContext) : IQueryHandler<GetCheckoutStatusQuery, object>
{
    public async Task<Result<object>> Handle(GetCheckoutStatusQuery query, CancellationToken cancellationToken)
    {
        SalePaymentAttempt? attempt = await context.SalePaymentAttempts.AsNoTracking()
            .SingleOrDefaultAsync(value => value.TransactionId == query.TransactionId, cancellationToken);
        if (attempt is null || attempt.UserId != userContext.UserId)
        {
            return Result.Failure<object>(Error.NotFound("Store.CheckoutNotFound", "Operación no encontrada."));
        }
        Sale? sale = await context.Sales.AsNoTracking()
            .SingleOrDefaultAsync(value => value.PaymentReference == $"IZIPAY:{query.TransactionId}", cancellationToken);
        return Result.Success<object>(sale is null ? new { status = "processing" } : new { status = "paid", sale.Id, sale.Total });
    }
}
