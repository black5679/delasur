using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Products;

internal sealed class GetProductByIdQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetProductByIdQuery, ProductResponse>
{
    public async Task<Result<ProductResponse>> Handle(
        GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        Product? product = await context.Products.AsNoTracking()
            .Include(x => x.Item)
            .Include(x => x.ProductType)
            .Include(x => x.Images)
            .Include(x => x.Materials).ThenInclude(x => x.Item)
            .Include(x => x.Materials).ThenInclude(x => x.SlotType)
            .SingleOrDefaultAsync(x => x.Id == query.Id, cancellationToken);
        if (product is null)
        {
            return Result.Failure<ProductResponse>(ProductErrors.NotFound(query.Id));
        }
        int stock = await context.ItemStocks.Where(x => x.ItemId == product.ItemId)
            .SumAsync(x => x.Stock, cancellationToken);
        return ProductMapper.Map(product, stock);
    }
}
