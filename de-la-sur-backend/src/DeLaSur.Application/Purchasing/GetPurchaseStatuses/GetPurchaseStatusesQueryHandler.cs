using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Purchasing.Get;

internal sealed class GetPurchaseStatusesQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetPurchaseStatusesQuery, IReadOnlyList<PurchaseStatusResponse>>
{
    public async Task<Result<IReadOnlyList<PurchaseStatusResponse>>> Handle(
        GetPurchaseStatusesQuery query,
        CancellationToken cancellationToken) =>
        await context.PurchaseStatuses
            .AsNoTracking()
            .Where(status => status.IsActive)
            .OrderBy(status => status.SortOrder)
            .Select(status => new PurchaseStatusResponse(status.Id, status.Code, status.Name, status.SortOrder))
            .ToListAsync(cancellationToken);
}
