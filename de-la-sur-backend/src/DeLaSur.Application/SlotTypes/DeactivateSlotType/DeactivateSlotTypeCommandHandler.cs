using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.SlotTypes.Deactivate;

internal sealed class DeactivateSlotTypeCommandHandler(IApplicationDbContext context)
    : ICommandHandler<DeactivateSlotTypeCommand>
{
    public async Task<Result> Handle(DeactivateSlotTypeCommand command, CancellationToken cancellationToken)
    {
        SlotType? slotType = await context.SlotTypes.SingleOrDefaultAsync(x => x.Id == command.Id, cancellationToken);
        if (slotType is null)
        {
            return Result.Failure(SlotTypeErrors.NotFound(command.Id));
        }
        slotType.Deactivate();
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
