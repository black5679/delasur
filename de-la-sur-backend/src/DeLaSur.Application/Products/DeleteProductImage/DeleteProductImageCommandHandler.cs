using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Abstractions.Storage;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Products;

internal sealed class DeleteProductImageCommandHandler(IApplicationDbContext context, ProductImageMutationScope images)
    : ICommandHandler<DeleteProductImageCommand>
{
    public Task<Result> Handle(DeleteProductImageCommand command, CancellationToken cancellationToken) =>
        images.ExecuteAsync(() => DeleteImage(command, cancellationToken), cancellationToken);

    private async Task<Result> DeleteImage(DeleteProductImageCommand command, CancellationToken cancellationToken)
    {
        ProductImage? image = await context.ProductImages.SingleOrDefaultAsync(
            x => x.Id == command.ImageId && x.ProductId == command.ProductId, cancellationToken);
        if (image is null)
        {
            return Result.Failure(ProductErrors.ImageNotFound(command.ImageId));
        }
        if (image.StorageKey is not null)
        {
            images.DeleteAfterCommit(image.StorageKey);
        }
        bool wasPrimary = image.IsPrimary;
        context.ProductImages.Remove(image);
        if (wasPrimary)
        {
            ProductImage? replacement = await context.ProductImages
                .Where(x => x.ProductId == command.ProductId && x.Id != command.ImageId)
                .OrderBy(x => x.SortOrder).FirstOrDefaultAsync(cancellationToken);
            replacement?.SetPrimary(true);
        }
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
