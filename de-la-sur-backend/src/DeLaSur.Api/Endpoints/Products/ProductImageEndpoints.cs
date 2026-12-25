using DeLaSur.Api.Extensions;
using DeLaSur.Api.Infrastructure;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Products;
using DeLaSur.SharedKernel;

namespace DeLaSur.Api.Endpoints.Products;

internal sealed class ProductImageEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("ProductImages/{id:int}", async (int id,
            IQueryHandler<GetProductImageFileQuery, ProductImageFileResponse> handler,
            CancellationToken cancellationToken) =>
        {
            Result<ProductImageFileResponse> result = await handler.Handle(new(id), cancellationToken);
            return result.Match(image => Results.File(image.Data, image.ContentType,
                enableRangeProcessing: true), CustomResults.Problem);
        }).WithTags(Tags.Products);
    }
}
