using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Billing.Get;

internal sealed class GetElectronicInvoicesQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetElectronicInvoicesQuery, PagedResponse<ElectronicInvoiceListResponse>>
{
    public async Task<Result<PagedResponse<ElectronicInvoiceListResponse>>> Handle(
        GetElectronicInvoicesQuery query,
        CancellationToken cancellationToken)
    {
        int page = Pagination.Page(query.Page); int pageSize = Pagination.PageSize(query.PageSize);
        IQueryable<ElectronicInvoice> source = context.ElectronicInvoices.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            string term = query.Search.Trim();
            int separatorIndex = term.IndexOf('-', StringComparison.Ordinal);
            if (separatorIndex > 0)
            {
                string series = term[..separatorIndex].Trim();
                string numberText = term[(separatorIndex + 1)..].Trim();
                bool seriesOnly = numberText.Length == 0;
                bool validNumberPrefix = numberText.Length is > 0 and <= 8 &&
                    numberText.All(char.IsDigit);
                long lowerNumber = 0;
                long upperNumber = -1;
                if (validNumberPrefix)
                {
                    long prefix = long.Parse(numberText, System.Globalization.CultureInfo.InvariantCulture);
                    long factor = 1;
                    for (int index = numberText.Length; index < 8; index++)
                    {
                        factor *= 10;
                    }
                    lowerNumber = prefix * factor;
                    upperNumber = lowerNumber + factor - 1;
                }
                source = source.Where(x => x.Series.Contains(series) &&
                    (seriesOnly || validNumberPrefix && x.Number >= lowerNumber && x.Number <= upperNumber));
            }
            else
            {
                source = source.Where(x => x.CustomerName.Contains(term) ||
                    x.CustomerDocumentNumber.Contains(term) || x.Series.Contains(term));
            }
        }
        if (query.Date.HasValue) { DateTime from = query.Date.Value.Date; DateTime to = from.AddDays(1); source = source.Where(x => x.CreatedAt >= from && x.CreatedAt < to); }
        if (query.StatusId.HasValue)
        {
            source = source.Where(x => x.StatusId == query.StatusId.Value);
        }
        int total = await source.CountAsync(cancellationToken);
        ElectronicInvoice[] invoices = await source
            .OrderByDescending(invoice => invoice.CreatedAt)
            .ThenByDescending(invoice => invoice.Id).Skip((page - 1) * pageSize).Take(pageSize)
            .ToArrayAsync(cancellationToken);

        ElectronicInvoiceListResponse[] items = invoices.Select(invoice => new ElectronicInvoiceListResponse(
                invoice.Id,
                invoice.SaleId,
                invoice.Type,
                invoice.Series,
                invoice.Number,
                invoice.CustomerDocumentNumber,
                invoice.CustomerName,
                invoice.Total,
                invoice.Status,
                invoice.ProviderMessage,
                invoice.ProviderDocumentReference,
                invoice.CreatedAt)).ToArray();
        return new PagedResponse<ElectronicInvoiceListResponse>(items, page, pageSize, total);
    }
}
