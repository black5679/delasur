using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Products;

internal sealed class UpdateProductCommandHandler(IApplicationDbContext context)
    : ICommandHandler<UpdateProductCommand>
{
    public async Task<Result> Handle(
        UpdateProductCommand command, CancellationToken cancellationToken)
    {
        Product? product = await context.Products.Include(x => x.Item).Include(x => x.Materials)
            .SingleOrDefaultAsync(x => x.Id == command.Id, cancellationToken);
        if (product is null)
        {
            return Result.Failure(ProductErrors.NotFound(command.Id));
        }
        if (!await context.ProductTypes.AnyAsync(
            x => x.Id == command.ProductTypeId && x.IsActive, cancellationToken) ||
            !await ProductValidation.AreRawMaterials(
                context, command.Materials, cancellationToken) ||
            !await ProductValidation.MatchesConfiguration(
                context, command.ProductTypeId, command.GemConfiguration,
                command.Materials, cancellationToken))
        {
            return Result.Failure(ProductErrors.InvalidMaterials);
        }
        string name = command.Name.Trim();
        if (await context.Products.AnyAsync(
            x => x.Id != command.Id && x.Item!.Name == name, cancellationToken))
        {
            return Result.Failure(ProductErrors.DuplicateName);
        }
        string sku = command.Sku.Trim().ToUpperInvariant();
        if (await context.Products.AnyAsync(
            x => x.Id != command.Id && x.Sku == sku, cancellationToken))
        {
            return Result.Failure(ProductErrors.DuplicateSku);
        }
        product.Item!.Update(name, command.Description, command.IsActive);
        product.UpdateDetails(
            command.ProductTypeId, sku, command.Collection,
            command.Subtype, command.GemConfiguration);
        product.IsActive = command.IsActive;
        product.ReplaceMaterials(command.Materials.Select(ProductValidation.ToValue));
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
