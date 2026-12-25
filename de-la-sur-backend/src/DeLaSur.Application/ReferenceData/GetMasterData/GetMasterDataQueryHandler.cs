using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;
using DeLaSur.Domain.Complaints;
using DeLaSur.Domain.Manufacturing;
using DeLaSur.Domain.Products;
using DeLaSur.Domain.Purchasing;
using DeLaSur.Domain.ReferenceData;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.ReferenceData;

internal sealed class GetMasterDataQueryHandler(IApplicationDbContext context)
    : IQueryHandler<GetMasterDataQuery, IReadOnlyList<MasterDataItemResponse>>
{
    public async Task<Result<IReadOnlyList<MasterDataItemResponse>>> Handle(
        GetMasterDataQuery query, CancellationToken cancellationToken)
    {
        if (query.Catalog == "product-subtypes")
        {
            return await context.ProductSubtypes.AsNoTracking().OrderBy(x => x.SortOrder)
                .Select(x => new MasterDataItemResponse(x.Id, x.Code, x.Name, x.SortOrder, x.IsActive,
                    x.ProductTypeId, null, null)).ToListAsync(cancellationToken);
        }
        if (query.Catalog == "measurement-units")
        {
            return await context.MeasurementUnits.AsNoTracking().OrderBy(x => x.SortOrder)
                .Select(x => new MasterDataItemResponse(x.Id, x.Code, x.Name, x.SortOrder, x.IsActive,
                    null, x.Symbol, null)).ToListAsync(cancellationToken);
        }
        if (query.Catalog == "complaint-statuses")
        {
            return await context.ComplaintStatuses.AsNoTracking().OrderBy(x => x.SortOrder)
                .Select(x => new MasterDataItemResponse(x.Id, x.Code, x.Name, x.SortOrder, x.IsActive,
                    null, null, x.IsFinal)).ToListAsync(cancellationToken);
        }
        if (query.Catalog == "purchase-statuses")
        {
            return await context.PurchaseStatuses.AsNoTracking().OrderBy(x => x.SortOrder)
                .Select(x => new MasterDataItemResponse(x.Id, x.Code, x.Name, x.SortOrder, x.IsActive))
                .ToListAsync(cancellationToken);
        }
        if (query.Catalog == "manufacturing-statuses")
        {
            return await context.ManufacturingStatuses.AsNoTracking().OrderBy(x => x.SortOrder)
                .Select(x => new MasterDataItemResponse(x.Id, x.Code, x.Name, x.SortOrder, x.IsActive))
                .ToListAsync(cancellationToken);
        }
        if (query.Catalog == "electronic-invoice-statuses")
        {
            return await context.ElectronicInvoiceStatuses.AsNoTracking().OrderBy(x => x.SortOrder)
                .Select(x => new MasterDataItemResponse(x.Id,
                    x.Code == ElectronicInvoiceStatusCode.Pending ? "Pending" :
                    x.Code == ElectronicInvoiceStatusCode.Processing ? "Processing" :
                    x.Code == ElectronicInvoiceStatusCode.Accepted ? "Accepted" : "Rejected",
                    x.Name, x.SortOrder, x.IsActive)).ToListAsync(cancellationToken);
        }
        IQueryable<ReferenceType>? source = query.Catalog switch
        {
            "identity-document-types" => context.IdentityDocumentTypes,
            "voucher-types" => context.VoucherTypes,
            "currencies" => context.Currencies,
            "payment-terms" => context.PaymentTerms,
            "product-collections" => context.ProductCollections,
            "gem-configurations" => context.GemConfigurationTypes,
            "weight-units" => context.WeightUnits,
            "material-shapes" => context.MaterialShapes,
            "material-positions" => context.MaterialPositions,
            "material-types" => context.MaterialTypes,
            _ => null
        };
        if (source is null)
        {
            return Result.Failure<IReadOnlyList<MasterDataItemResponse>>(
                Error.NotFound("MasterData.CatalogNotFound", "El catálogo solicitado no existe."));
        }
        return await source.AsNoTracking().OrderBy(x => x.SortOrder)
            .Select(x => new MasterDataItemResponse(x.Id, x.Code, x.Name, x.SortOrder, x.IsActive))
            .ToListAsync(cancellationToken);
    }
}
