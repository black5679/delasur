using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.ReferenceData;

internal sealed class GetReferenceDataQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetReferenceDataQuery, ReferenceDataResponse>
{
    public async Task<Result<ReferenceDataResponse>> Handle(GetReferenceDataQuery query,
        CancellationToken cancellationToken)
    {
        ReferenceOption[] identityDocumentTypes = await context.IdentityDocumentTypes.AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.SortOrder).Select(x => new ReferenceOption(x.Code, x.Name))
            .ToArrayAsync(cancellationToken);
        ReferenceOption[] voucherTypes = await context.VoucherTypes.AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.SortOrder).Select(x => new ReferenceOption(x.Code, x.Name))
            .ToArrayAsync(cancellationToken);
        ReferenceOption[] currencies = await context.Currencies.AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.SortOrder).Select(x => new ReferenceOption(x.Code, x.Name))
            .ToArrayAsync(cancellationToken);
        ReferenceOption[] paymentTerms = await context.PaymentTerms.AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.SortOrder).Select(x => new ReferenceOption(x.Code, x.Name))
            .ToArrayAsync(cancellationToken);
        ReferenceOption[] complaintStatuses = await context.ComplaintStatuses.AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.SortOrder).Select(x => new ReferenceOption(x.Code, x.Name))
            .ToArrayAsync(cancellationToken);

        ReferenceOption[] productCollections = await context.ProductCollections.AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.SortOrder).Select(x => new ReferenceOption(x.Code, x.Name))
            .ToArrayAsync(cancellationToken);
        ProductSubtypeOption[] productSubtypes = await context.ProductSubtypes.AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.SortOrder)
            .Select(x => new ProductSubtypeOption(x.Code, x.Name, x.ProductTypeId)).ToArrayAsync(cancellationToken);
        ReferenceOption[] gemConfigurations = await context.GemConfigurationTypes.AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.SortOrder).Select(x => new ReferenceOption(x.Code, x.Name))
            .ToArrayAsync(cancellationToken);
        ReferenceOption[] weightUnits = await context.WeightUnits.AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.SortOrder).Select(x => new ReferenceOption(x.Code, x.Name))
            .ToArrayAsync(cancellationToken);
        ReferenceOption[] materialShapes = await context.MaterialShapes.AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.SortOrder).Select(x => new ReferenceOption(x.Code, x.Name))
            .ToArrayAsync(cancellationToken);
        ReferenceOption[] materialPositions = await context.MaterialPositions.AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.SortOrder).Select(x => new ReferenceOption(x.Code, x.Name))
            .ToArrayAsync(cancellationToken);
        ReferenceOption[] materialTypes = await context.MaterialTypes.AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.SortOrder).Select(x => new ReferenceOption(x.Code, x.Name))
            .ToArrayAsync(cancellationToken);
        MeasurementUnitOption[] measurementUnits = await context.MeasurementUnits.AsNoTracking()
            .Where(x => x.IsActive).OrderBy(x => x.SortOrder)
            .Select(x => new MeasurementUnitOption(x.Id, x.Code, x.Name, x.Symbol)).ToArrayAsync(cancellationToken);

        return new ReferenceDataResponse(identityDocumentTypes, voucherTypes, currencies, paymentTerms,
            complaintStatuses, productCollections, productSubtypes, gemConfigurations, weightUnits,
            materialShapes, materialPositions, materialTypes, measurementUnits);
    }
}
