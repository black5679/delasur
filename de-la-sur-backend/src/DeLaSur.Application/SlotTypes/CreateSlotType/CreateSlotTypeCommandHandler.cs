using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.SlotTypes.Create;

internal sealed class CreateSlotTypeCommandHandler(IApplicationDbContext context)
    : ICommandHandler<CreateSlotTypeCommand, int>
{
    public async Task<Result<int>> Handle(CreateSlotTypeCommand command, CancellationToken cancellationToken)
    {
        string code = command.Code.Trim().ToUpperInvariant();
        if (await context.SlotTypes.AnyAsync(x => x.Code == code, cancellationToken))
        {
            return Result.Failure<int>(SlotTypeErrors.DuplicateCode);
        }
        var slotType = new SlotType(code, command.Name, command.MaterialType);
        context.SlotTypes.Add(slotType);
        await context.SaveChangesAsync(cancellationToken);
        return slotType.Id;
    }
}
