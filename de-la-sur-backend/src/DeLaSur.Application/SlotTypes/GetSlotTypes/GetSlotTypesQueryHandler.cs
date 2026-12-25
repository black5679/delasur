using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.SlotTypes.Get;

internal sealed class GetSlotTypesQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetSlotTypesQuery, IReadOnlyList<SlotTypeResponse>>
{
    public async Task<Result<IReadOnlyList<SlotTypeResponse>>> Handle(GetSlotTypesQuery query, CancellationToken cancellationToken) =>
        await context.SlotTypes.AsNoTracking().OrderBy(x => x.Name)
            .Select(x => new SlotTypeResponse(x.Id, x.Code, x.Name, x.MaterialType, x.IsActive))
            .ToListAsync(cancellationToken);
}
