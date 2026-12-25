using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Products;

internal sealed class CreateProductCommandHandler(IApplicationDbContext context)
    : ICommandHandler<CreateProductCommand, int>
{
    public async Task<Result<int>> Handle(
        CreateProductCommand command, CancellationToken cancellationToken)
    {
        if (!await context.ProductTypes.AnyAsync(
            x => x.Id == command.ProductTypeId && x.IsActive, cancellationToken) ||
            !await ProductValidation.AreRawMaterials(
                context, command.Materials, cancellationToken) ||
            !await ProductValidation.MatchesConfiguration(
                context, command.ProductTypeId, command.GemConfiguration,
                command.Materials, cancellationToken))
        {
            return Result.Failure<int>(ProductErrors.InvalidMaterials);
        }
        string name = command.Name.Trim();
        if (await context.Products.AnyAsync(x => x.Item!.Name == name, cancellationToken))
        {
            return Result.Failure<int>(ProductErrors.DuplicateName);
        }
        string sku = command.Sku.Trim().ToUpperInvariant();
        if (await context.Products.AnyAsync(x => x.Sku == sku, cancellationToken))
        {
            return Result.Failure<int>(ProductErrors.DuplicateSku);
        }
        var item = new Item(name, command.Description);
        context.Items.Add(item);
        await context.SaveChangesAsync(cancellationToken);
        var product = new Product(
            item.Id, command.ProductTypeId, sku, command.Collection,
            command.Subtype, command.GemConfiguration);
        product.ReplaceMaterials(command.Materials.Select(ProductValidation.ToValue));
        context.Products.Add(product);
        await context.SaveChangesAsync(cancellationToken);
        return product.Id;
    }
}
