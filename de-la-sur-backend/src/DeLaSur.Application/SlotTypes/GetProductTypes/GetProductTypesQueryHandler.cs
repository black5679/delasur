using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.SlotTypes.Get;

internal sealed class GetProductTypesQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetProductTypesQuery, IReadOnlyList<ProductTypeResponse>>
{
    public async Task<Result<IReadOnlyList<ProductTypeResponse>>> Handle(GetProductTypesQuery query, CancellationToken cancellationToken) =>
        await context.ProductTypes.AsNoTracking().OrderBy(x => x.Name)
            .Select(x => new ProductTypeResponse(x.Id, x.Code, x.Name, x.IsActive))
            .ToListAsync(cancellationToken);
}
