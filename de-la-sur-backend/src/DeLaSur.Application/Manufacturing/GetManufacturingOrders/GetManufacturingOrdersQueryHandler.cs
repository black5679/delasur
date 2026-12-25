using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Manufacturing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Manufacturing.Get;

internal sealed class GetManufacturingOrdersQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetManufacturingOrdersQuery, DeLaSur.Application.Abstractions.Data.PagedResponse<ManufacturingOrderResponse>>
{
    public async Task<Result<DeLaSur.Application.Abstractions.Data.PagedResponse<ManufacturingOrderResponse>>> Handle(
        GetManufacturingOrdersQuery query, CancellationToken cancellationToken)
    {
        int page = DeLaSur.Application.Abstractions.Data.Pagination.Page(query.Page); int pageSize = DeLaSur.Application.Abstractions.Data.Pagination.PageSize(query.PageSize);
        IQueryable<ManufacturingOrder> source = context.ManufacturingOrders.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search)) { string term = query.Search.Trim(); source = source.Where(x => x.Product!.Item!.Name.Contains(term) || x.DestinationVault!.Name.Contains(term)); }
        if (Enum.TryParse(query.Status, true, out ManufacturingStatus status))
        {
            int statusId = (int)status;
            source = source.Where(x => x.StatusId == statusId);
        }
        int total = await source.CountAsync(cancellationToken);
        List<ManufacturingOrder> orders = await source
            .Include(x => x.Product).ThenInclude(x => x!.Item)
            .Include(x => x.DestinationVault)
            .Include(x => x.Materials).ThenInclude(x => x.ItemStock).ThenInclude(x => x!.Vault)
            .OrderByDescending(x => x.Id)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync(cancellationToken);

        return new DeLaSur.Application.Abstractions.Data.PagedResponse<ManufacturingOrderResponse>(orders.Select(ManufacturingOrderMapper.Map).ToList(), page, pageSize, total);
    }
}
