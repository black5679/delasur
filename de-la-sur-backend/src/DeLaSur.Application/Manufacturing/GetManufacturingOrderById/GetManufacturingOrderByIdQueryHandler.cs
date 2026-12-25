using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Manufacturing.Get;
using DeLaSur.Domain.Manufacturing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Manufacturing.GetById;

internal sealed class GetManufacturingOrderByIdQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetManufacturingOrderByIdQuery, ManufacturingOrderResponse>
{
    public async Task<Result<ManufacturingOrderResponse>> Handle(
        GetManufacturingOrderByIdQuery query, CancellationToken cancellationToken)
    {
        ManufacturingOrder? order = await context.ManufacturingOrders.AsNoTracking()
            .Include(x => x.Product).ThenInclude(x => x!.Item)
            .Include(x => x.DestinationVault)
            .Include(x => x.Materials).ThenInclude(x => x.ItemStock).ThenInclude(x => x!.Vault)
            .SingleOrDefaultAsync(x => x.Id == query.Id, cancellationToken);

        return order is null
            ? Result.Failure<ManufacturingOrderResponse>(ManufacturingErrors.NotFound(query.Id))
            : ManufacturingOrderMapper.Map(order);
    }
}
