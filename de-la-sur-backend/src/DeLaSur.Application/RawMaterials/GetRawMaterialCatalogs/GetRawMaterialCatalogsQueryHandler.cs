using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.RawMaterials;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.RawMaterials.Get;

internal sealed class GetRawMaterialCatalogsQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetRawMaterialCatalogsQuery, RawMaterialCatalogsResponse>
{
    public async Task<Result<RawMaterialCatalogsResponse>> Handle(
        GetRawMaterialCatalogsQuery query, CancellationToken cancellationToken)
    {
        List<LookupResponse> clarities = await context.Clarities.AsNoTracking().OrderBy(value => value.Name)
            .Select(value => new LookupResponse(value.Id, value.Code, value.Name)).ToListAsync(cancellationToken);
        List<ColorLookupResponse> colors = await context.Colors.AsNoTracking().OrderBy(value => value.Name)
            .Select(value => new ColorLookupResponse(value.Id, value.Code, value.Name, value.ColorHex)).ToListAsync(cancellationToken);
        List<LookupResponse> cuts = await context.Cuts.AsNoTracking().OrderBy(value => value.Name)
            .Select(value => new LookupResponse(value.Id, value.Code, value.Name)).ToListAsync(cancellationToken);
        List<LookupResponse> gemSubcategories = await context.GemSubcategories.AsNoTracking().OrderBy(value => value.Name)
            .Select(value => new LookupResponse(value.Id, value.Code, value.Name)).ToListAsync(cancellationToken);
        List<LookupResponse> metalSubcategories = await context.MetalSubcategories.AsNoTracking().OrderBy(value => value.Name)
            .Select(value => new LookupResponse(value.Id, value.Code, value.Name)).ToListAsync(cancellationToken);
        List<PurityLookupResponse> purities = await context.Purities.AsNoTracking().OrderBy(value => value.Name)
            .Select(value => new PurityLookupResponse(value.Id, value.MetalSubcategoryId, value.Code, value.Name))
            .ToListAsync(cancellationToken);
        return new RawMaterialCatalogsResponse(clarities, colors, cuts, gemSubcategories, metalSubcategories, purities);
    }
}
