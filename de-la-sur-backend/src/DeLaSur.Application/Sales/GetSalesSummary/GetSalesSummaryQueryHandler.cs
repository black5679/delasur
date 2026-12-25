using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;
using DeLaSur.Domain.Sales;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Sales.Get;

internal sealed class GetSalesSummaryQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetSalesSummaryQuery, SalesSummaryResponse>
{
    public async Task<Result<SalesSummaryResponse>> Handle(GetSalesSummaryQuery query, CancellationToken cancellationToken)
    {
        DateTime today = DateTime.UtcNow.Date;
        DateTime tomorrow = today.AddDays(1);
        int todayCount = await context.Sales.AsNoTracking().CountAsync(x => x.SaleDate >= today && x.SaleDate < tomorrow, cancellationToken);
        decimal todayTotal = await context.Sales.AsNoTracking().Where(x => x.SaleDate >= today && x.SaleDate < tomorrow).SumAsync(x => x.Total, cancellationToken);
        int pendingInvoices = await context.ElectronicInvoices.AsNoTracking().CountAsync(x => x.StatusId == 1, cancellationToken);
        return new SalesSummaryResponse(todayCount, todayTotal, pendingInvoices);
    }
}
