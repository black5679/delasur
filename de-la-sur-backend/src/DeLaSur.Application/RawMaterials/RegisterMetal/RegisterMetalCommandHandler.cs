using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.RawMaterials;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.RawMaterials.RegisterMetal;

internal sealed class RegisterMetalCommandHandler(IApplicationDbContext context)
    : ICommandHandler<RegisterMetalCommand, int>
{
    public async Task<Result<int>> Handle(RegisterMetalCommand command, CancellationToken cancellationToken)
    {
        string? colorName = await context.Colors
            .Where(value => value.Id == command.ColorId)
            .Select(value => value.Name)
            .SingleOrDefaultAsync(cancellationToken);
        string? purityCode = await context.Purities
            .Where(value => value.Id == command.PurityId && value.MetalSubcategoryId == command.MetalSubcategoryId)
            .Select(value => value.Code)
            .SingleOrDefaultAsync(cancellationToken);
        string? subcategoryName = await context.MetalSubcategories
            .Where(value => value.Id == command.MetalSubcategoryId)
            .Select(value => value.Name)
            .SingleOrDefaultAsync(cancellationToken);

        if (colorName is null || purityCode is null || subcategoryName is null)
        {
            return Result.Failure<int>(RawMaterialErrors.InvalidCatalog);
        }

        string name = $"{subcategoryName} · {colorName} · {purityCode}";
        if (await context.Items.AnyAsync(item => item.Name == name, cancellationToken))
        {
            return Result.Failure<int>(RawMaterialErrors.DuplicateName);
        }

        var metal = new Metal(command.ColorId, command.PurityId,
            command.MetalSubcategoryId, name, command.Description);
        await context.Metals.AddAsync(metal, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
        return metal.Id;
    }
}
