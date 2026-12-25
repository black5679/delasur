using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.SlotTypes.Update;

internal sealed class UpdateSlotTypeCommandHandler(IApplicationDbContext context)
    : ICommandHandler<UpdateSlotTypeCommand>
{
    public async Task<Result> Handle(UpdateSlotTypeCommand command, CancellationToken cancellationToken)
    {
        SlotType? slotType = await context.SlotTypes.SingleOrDefaultAsync(x => x.Id == command.Id, cancellationToken);
        if (slotType is null)
        {
            return Result.Failure(SlotTypeErrors.NotFound(command.Id));
        }
        string code = command.Code.Trim().ToUpperInvariant();
        if (await context.SlotTypes.AnyAsync(x => x.Id != command.Id && x.Code == code, cancellationToken))
        {
            return Result.Failure(SlotTypeErrors.DuplicateCode);
        }
        slotType.Update(code, command.Name, command.MaterialType, command.IsActive);
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
