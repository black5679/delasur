using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;

namespace DeLaSur.Application.Products;

public sealed record ProductImageUpload(string FileName, string ContentType, byte[] Data);
public sealed record CreateProductWithImagesCommand(CreateProductCommand Product, IReadOnlyList<ProductImageUpload> Images) : ICommand<int>;
public sealed record UpdateProductWithImagesCommand(UpdateProductCommand Product, IReadOnlyList<int> DeletedImageIds, IReadOnlyList<ProductImageUpload> Images) : ICommand;

internal sealed class CreateProductWithImagesCommandHandler(
    ICommandHandler<CreateProductCommand, int> productHandler,
    ICommandHandler<AddProductImageCommand, int> imageHandler,
    ProductImageMutationScope images) : ICommandHandler<CreateProductWithImagesCommand, int>
{
    public Task<Result<int>> Handle(CreateProductWithImagesCommand command, CancellationToken cancellationToken) =>
        images.ExecuteAsync(() => Create(command, cancellationToken), cancellationToken);

    private async Task<Result<int>> Create(CreateProductWithImagesCommand command, CancellationToken cancellationToken)
    {
        if (command.Images.Count > 6)
        {
            return Result.Failure<int>(DeLaSur.Domain.Products.ProductErrors.ImageLimit);
        }
        Result<int> created = await productHandler.Handle(command.Product, cancellationToken);
        if (created.IsFailure)
        {
            return created;
        }
        for (int index = 0; index < command.Images.Count; index++)
        {
            ProductImageUpload file = command.Images[index];
            Result<int> added = await imageHandler.Handle(new(created.Value, file.FileName, file.ContentType, file.Data, index == 0), cancellationToken);
            if (added.IsFailure)
            {
                return Result.Failure<int>(added.Error);
            }
        }
        return created;
    }
}

internal sealed class UpdateProductWithImagesCommandHandler(
    ICommandHandler<UpdateProductCommand> productHandler,
    ICommandHandler<AddProductImageCommand, int> imageHandler,
    ICommandHandler<DeleteProductImageCommand> deleteImageHandler,
    ProductImageMutationScope images) : ICommandHandler<UpdateProductWithImagesCommand>
{
    public Task<Result> Handle(UpdateProductWithImagesCommand command, CancellationToken cancellationToken) =>
        images.ExecuteAsync(() => Update(command, cancellationToken), cancellationToken);

    private async Task<Result> Update(UpdateProductWithImagesCommand command, CancellationToken cancellationToken)
    {
        if (command.Images.Count > 6)
        {
            return Result.Failure(DeLaSur.Domain.Products.ProductErrors.ImageLimit);
        }
        Result updated = await productHandler.Handle(command.Product, cancellationToken);
        if (updated.IsFailure)
        {
            return updated;
        }
        foreach (int imageId in command.DeletedImageIds.Distinct())
        {
            Result deleted = await deleteImageHandler.Handle(new(command.Product.Id, imageId), cancellationToken);
            if (deleted.IsFailure)
            {
                return deleted;
            }
        }
        foreach (ProductImageUpload file in command.Images)
        {
            Result<int> added = await imageHandler.Handle(new(command.Product.Id, file.FileName, file.ContentType, file.Data, false), cancellationToken);
            if (added.IsFailure)
            {
                return Result.Failure(added.Error);
            }
        }
        return Result.Success();
    }
}
