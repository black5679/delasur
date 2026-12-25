using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Purchasing.Get;

internal sealed class GetPurchaseQueryHandler : IQueryHandler<GetPurchaseQuery, DeLaSur.Application.Abstractions.Data.PagedResponse<GetPurchaseResponse>>
{
    private readonly IApplicationDbContext context;
    public GetPurchaseQueryHandler(IApplicationDbContext context)
    {
        this.context = context;
    }
    public async Task<Result<DeLaSur.Application.Abstractions.Data.PagedResponse<GetPurchaseResponse>>> Handle(GetPurchaseQuery query, CancellationToken cancellationToken)
    {
        int page = DeLaSur.Application.Abstractions.Data.Pagination.Page(query.Page); int pageSize = DeLaSur.Application.Abstractions.Data.Pagination.PageSize(query.PageSize);
        IQueryable<DeLaSur.Domain.Purchasing.Purchase> source = context.Purchases.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search)) { string term = query.Search.Trim(); source = source.Where(x => x.DocumentNumber.Contains(term) || x.Supplier!.Name.Contains(term)); }
        if (query.DateFrom.HasValue)
        {
            source = source.Where(x => x.PurchaseDate >= query.DateFrom.Value.Date);
        }
        if (query.DateTo.HasValue) { DateTime to = query.DateTo.Value.Date.AddDays(1); source = source.Where(x => x.PurchaseDate < to); }
        int? statusId = query.Status switch { "Pending" => 1, "Confirmed" => 2, "Received" => 3, "Cancelled" => 4, _ => null };
        if (statusId.HasValue)
        {
            source = source.Where(x => x.StatusId == statusId.Value);
        }
        int total = await source.CountAsync(cancellationToken);
        List<GetPurchaseResponse> purchases = await source
            .OrderByDescending(x => x.PurchaseDate).ThenByDescending(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new GetPurchaseResponse(x.Id, x.SupplierId, x.Supplier!.Name, x.PurchaseDate, x.DocumentNumber,
                x.Currency, x.StatusId == 1 ? "Pending" : x.StatusId == 2 ? "Confirmed" : x.StatusId == 3 ? "Received" : "Cancelled", x.Total))
            .ToListAsync(cancellationToken);
        return new DeLaSur.Application.Abstractions.Data.PagedResponse<GetPurchaseResponse>(purchases, page, pageSize, total);
    }
}
