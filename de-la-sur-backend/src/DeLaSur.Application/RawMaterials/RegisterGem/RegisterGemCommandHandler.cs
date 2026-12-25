using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.RawMaterials;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.RawMaterials.RegisterGem;

internal sealed class RegisterGemCommandHandler(IApplicationDbContext context)
    : ICommandHandler<RegisterGemCommand, int>
{
    public async Task<Result<int>> Handle(RegisterGemCommand command, CancellationToken cancellationToken)
    {
        string? clarityCode = await context.Clarities
            .Where(value => value.Id == command.ClarityId)
            .Select(value => value.Code)
            .SingleOrDefaultAsync(cancellationToken);
        string? colorName = await context.Colors
            .Where(value => value.Id == command.ColorId)
            .Select(value => value.Name)
            .SingleOrDefaultAsync(cancellationToken);
        string? cutName = await context.Cuts
            .Where(value => value.Id == command.CutId)
            .Select(value => value.Name)
            .SingleOrDefaultAsync(cancellationToken);
        string? subcategoryName = await context.GemSubcategories
            .Where(value => value.Id == command.GemSubcategoryId)
            .Select(value => value.Name)
            .SingleOrDefaultAsync(cancellationToken);

        if (clarityCode is null || colorName is null || cutName is null || subcategoryName is null)
        {
            return Result.Failure<int>(RawMaterialErrors.InvalidCatalog);
        }

        string name = $"{subcategoryName} · {colorName} · {clarityCode} · {cutName}";
        if (await context.Items.AnyAsync(item => item.Name == name, cancellationToken))
        {
            return Result.Failure<int>(RawMaterialErrors.DuplicateName);
        }

        var gem = new Gem(command.ClarityId, command.ColorId, command.CutId,
            command.GemSubcategoryId, name, command.Description);
        await context.Gems.AddAsync(gem, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return gem.Id;
    }
}
