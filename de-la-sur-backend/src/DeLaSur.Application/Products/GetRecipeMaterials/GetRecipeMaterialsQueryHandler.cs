using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Products;

internal sealed class GetRecipeMaterialsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetRecipeMaterialsQuery, IReadOnlyList<RecipeMaterialResponse>>
{
    public async Task<Result<IReadOnlyList<RecipeMaterialResponse>>> Handle(
        GetRecipeMaterialsQuery query, CancellationToken cancellationToken)
    {
        List<RecipeMaterialResponse> gems = await context.Gems.AsNoTracking()
            .Select(x => new RecipeMaterialResponse(x.ItemId, x.Item!.Name, "Gem"))
            .ToListAsync(cancellationToken);
        List<RecipeMaterialResponse> metals = await context.Metals.AsNoTracking()
            .Select(x => new RecipeMaterialResponse(x.ItemId, x.Item!.Name, "Metal"))
            .ToListAsync(cancellationToken);
        return gems.Concat(metals).OrderBy(x => x.Name).ToList();
    }
}
