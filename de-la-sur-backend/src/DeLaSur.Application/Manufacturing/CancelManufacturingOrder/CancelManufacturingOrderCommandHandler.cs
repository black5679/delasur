using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Manufacturing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Manufacturing.Cancel;

internal sealed class CancelManufacturingOrderCommandHandler(IApplicationDbContext context)
    : ICommandHandler<CancelManufacturingOrderCommand>
{
    public async Task<Result> Handle(
        CancelManufacturingOrderCommand command, CancellationToken cancellationToken)
    {
        ManufacturingOrder? order = await context.ManufacturingOrders
            .SingleOrDefaultAsync(x => x.Id == command.Id, cancellationToken);

        if (order is null)
        {
            return Result.Failure(ManufacturingErrors.NotFound(command.Id));
        }

        if (order.Status != ManufacturingStatus.Pending)
        {
            return Result.Failure(ManufacturingErrors.InvalidState);
        }

        order.Cancel();
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
