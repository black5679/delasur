using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Abstractions.Storage;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Products;

internal sealed class AddProductImageCommandHandler(IApplicationDbContext context, ProductImageMutationScope images)
    : ICommandHandler<AddProductImageCommand, int>
{
    public Task<Result<int>> Handle(AddProductImageCommand command, CancellationToken cancellationToken) =>
        images.ExecuteAsync(() => AddImage(command, cancellationToken), cancellationToken);

    private async Task<Result<int>> AddImage(AddProductImageCommand command, CancellationToken cancellationToken)
    {
        if (!await context.Products.AnyAsync(
            x => x.Id == command.ProductId && x.IsActive && x.Item!.IsActive, cancellationToken))
        {
            return Result.Failure<int>(ProductErrors.NotFound(command.ProductId));
        }
        List<ProductImage> existing = await context.ProductImages
            .Where(x => x.ProductId == command.ProductId).OrderBy(x => x.SortOrder)
            .ToListAsync(cancellationToken);
        if (existing.Count >= 6)
        {
            return Result.Failure<int>(ProductErrors.ImageLimit);
        }
        bool primary = command.IsPrimary || existing.Count == 0;
        if (primary)
        {
            foreach (ProductImage image in existing)
            {
                image.SetPrimary(false);
            }
        }
        string extension = Path.GetExtension(command.FileName);
        string storageKey = $"products/{command.ProductId}/{Guid.NewGuid():N}{extension}";
        await images.UploadAsync(storageKey, command.Data, command.ContentType, cancellationToken);
        var productImage = new ProductImage(command.ProductId, command.FileName, command.ContentType,
            storageKey, primary, existing.Count + 1);
        context.ProductImages.Add(productImage);
        await context.SaveChangesAsync(cancellationToken);
        return productImage.Id;
    }
}
