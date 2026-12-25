using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Abstractions.Storage;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Products;

internal sealed class GetProductImageFileQueryHandler(IApplicationDbContext context, IFileStorage fileStorage)
    : IQueryHandler<GetProductImageFileQuery, ProductImageFileResponse>
{
    public async Task<Result<ProductImageFileResponse>> Handle(
        GetProductImageFileQuery query, CancellationToken cancellationToken)
    {
        var image = await context.ProductImages.AsNoTracking()
            .Where(x => x.Id == query.Id)
            .Select(x => new { x.Data, x.StorageKey, x.ContentType, x.FileName })
            .SingleOrDefaultAsync(cancellationToken);
        if (image is null)
        {
            return Result.Failure<ProductImageFileResponse>(ProductErrors.ImageNotFound(query.Id));
        }

        byte[] data = image.StorageKey is not null
            ? await fileStorage.DownloadAsync(image.StorageKey, cancellationToken)
            : image.Data ?? [];
        return new ProductImageFileResponse(data, image.ContentType, image.FileName);
    }
}
