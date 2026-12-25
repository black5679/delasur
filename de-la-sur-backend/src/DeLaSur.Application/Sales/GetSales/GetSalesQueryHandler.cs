using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;
using DeLaSur.Domain.Sales;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Sales.Get;

internal sealed class GetSalesQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetSalesQuery, PagedResponse<SaleResponse>>
{
    public async Task<Result<PagedResponse<SaleResponse>>> Handle(
        GetSalesQuery query,
        CancellationToken cancellationToken)
    {
        int page = Pagination.Page(query.Page); int pageSize = Pagination.PageSize(query.PageSize);
        IQueryable<Sale> source = context.Sales.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search)) { string term = query.Search.Trim(); source = source.Where(x => x.CustomerName.Contains(term) || x.CustomerDocumentNumber.Contains(term)); }
        if (query.Date.HasValue) { DateTime from = query.Date.Value.Date; DateTime to = from.AddDays(1); source = source.Where(x => x.SaleDate >= from && x.SaleDate < to); }
        if (query.StatusId.HasValue)
        {
            source = source.Where(x => context.ElectronicInvoices.Any(i => i.SaleId == x.Id && i.StatusId == query.StatusId));
        }
        int total = await source.CountAsync(cancellationToken);
        Sale[] sales = await source
            .Include(sale => sale.Items)
            .OrderByDescending(sale => sale.SaleDate)
            .ThenByDescending(sale => sale.Id).Skip((page - 1) * pageSize).Take(pageSize)
            .ToArrayAsync(cancellationToken);
        Dictionary<int, ElectronicInvoice> invoices = await context.ElectronicInvoices.AsNoTracking()
            .Include(invoice => invoice.StatusDefinition)
            .Where(invoice => invoice.SaleId != null)
            .ToDictionaryAsync(invoice => invoice.SaleId!.Value, cancellationToken);

        SaleResponse[] items = sales.Select(sale =>
        {
            invoices.TryGetValue(sale.Id, out ElectronicInvoice? invoice);
            return new SaleResponse(
                sale.Id,
                sale.SaleDate,
                sale.CustomerDocumentNumber,
                sale.CustomerName,
                sale.Total,
                sale.PaymentReference,
                sale.Items.Sum(item => item.Quantity),
                invoice?.Id,
                invoice?.StatusId,
                invoice?.StatusDefinition?.Name,
                invoice?.Status);
        }).ToArray();
        return new PagedResponse<SaleResponse>(items, page, pageSize, total);
    }
}
