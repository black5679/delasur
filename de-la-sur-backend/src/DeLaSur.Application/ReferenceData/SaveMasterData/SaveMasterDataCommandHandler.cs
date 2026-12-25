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

internal sealed class SaveMasterDataCommandHandler(IApplicationDbContext context)
    : ICommandHandler<SaveMasterDataCommand, int>
{
    public async Task<Result<int>> Handle(SaveMasterDataCommand command, CancellationToken cancellationToken)
    {
        string code = command.Code.Trim();
        if (IsProtected(command.Catalog) && (!command.Id.HasValue || !command.IsActive))
        {
            return Result.Failure<int>(Error.Problem("MasterData.ProtectedCatalog",
                "Este catálogo es estructural: no permite crear ni desactivar registros."));
        }
        return command.Catalog switch
        {
            "identity-document-types" => await Save(context.IdentityDocumentTypes,
                () => new IdentityDocumentType(code, command.Name, command.SortOrder), command, cancellationToken),
            "voucher-types" => await Save(context.VoucherTypes,
                () => new VoucherType(code, command.Name, command.SortOrder), command, cancellationToken),
            "currencies" => await Save(context.Currencies,
                () => new Currency(code, command.Name, command.SortOrder), command, cancellationToken),
            "payment-terms" => await Save(context.PaymentTerms,
                () => new PaymentTerm(code, command.Name, command.SortOrder), command, cancellationToken),
            "product-collections" => await Save(context.ProductCollections,
                () => new ProductCollection(code, command.Name, command.SortOrder), command, cancellationToken),
            "gem-configurations" => await Save(context.GemConfigurationTypes,
                () => new GemConfigurationType(code, command.Name, command.SortOrder), command, cancellationToken),
            "weight-units" => await Save(context.WeightUnits,
                () => new WeightUnit(code, command.Name, command.SortOrder), command, cancellationToken),
            "material-shapes" => await Save(context.MaterialShapes,
                () => new MaterialShape(code, command.Name, command.SortOrder), command, cancellationToken),
            "material-positions" => await Save(context.MaterialPositions,
                () => new MaterialPosition(code, command.Name, command.SortOrder), command, cancellationToken),
            "material-types" => await Save(context.MaterialTypes,
                () => new MaterialType(code, command.Name, command.SortOrder), command, cancellationToken),
            "product-subtypes" => await SaveSubtype(command, code, cancellationToken),
            "measurement-units" => await SaveMeasurement(command, code, cancellationToken),
            "complaint-statuses" => await SaveComplaintStatus(command, code, cancellationToken),
            "purchase-statuses" => await SavePurchaseStatus(command, code, cancellationToken),
            "manufacturing-statuses" => await SaveManufacturingStatus(command, cancellationToken),
            "electronic-invoice-statuses" => await SaveElectronicInvoiceStatus(command, cancellationToken),
            _ => Result.Failure<int>(Error.NotFound("MasterData.CatalogNotFound",
                "El catálogo solicitado no existe."))
        };
    }

    private async Task<Result<int>> Save<T>(DbSet<T> set, Func<T> create, SaveMasterDataCommand command,
        CancellationToken cancellationToken) where T : ReferenceType
    {
        T? entity = command.Id.HasValue
            ? await set.SingleOrDefaultAsync(x => x.Id == command.Id.Value, cancellationToken) : null;
        if (command.Id.HasValue && entity is null)
        {
            return NotFound(command.Id.Value);
        }

        if (entity is null)
        {
            if (await set.AnyAsync(x => x.Code == command.Code.Trim(), cancellationToken))
            {
                return Duplicate();
            }

            entity = create();
            set.Add(entity);
        }
        else
        {
            entity.Update(command.Name, command.SortOrder, command.IsActive);
        }

        await context.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    private async Task<Result<int>> SaveSubtype(SaveMasterDataCommand command, string code,
        CancellationToken cancellationToken)
    {
        if (!command.ParentId.HasValue || !await context.ProductTypes.AnyAsync(
            x => x.Id == command.ParentId && x.IsActive, cancellationToken))
        {
            return InvalidExtra();
        }

        ProductSubtype? entity = command.Id.HasValue ? await context.ProductSubtypes.SingleOrDefaultAsync(
            x => x.Id == command.Id, cancellationToken) : null;
        if (command.Id.HasValue && entity is null)
        {
            return NotFound(command.Id.Value);
        }

        if (entity is null)
        {
            if (await context.ProductSubtypes.AnyAsync(x => x.Code == code, cancellationToken))
            {
                return Duplicate();
            }

            entity = new ProductSubtype(command.ParentId.Value, code, command.Name, command.SortOrder);
            context.ProductSubtypes.Add(entity);
        }
        else
        {
            entity.UpdateSubtype(command.ParentId.Value, command.Name, command.SortOrder, command.IsActive);
        }

        await context.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    private async Task<Result<int>> SaveMeasurement(SaveMasterDataCommand command, string code,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(command.Symbol))
        {
            return InvalidExtra();
        }

        MeasurementUnit? entity = command.Id.HasValue ? await context.MeasurementUnits.SingleOrDefaultAsync(
            x => x.Id == command.Id, cancellationToken) : null;
        if (command.Id.HasValue && entity is null)
        {
            return NotFound(command.Id.Value);
        }

        if (entity is null)
        {
            if (await context.MeasurementUnits.AnyAsync(x => x.Code == code, cancellationToken))
            {
                return Duplicate();
            }

            entity = new MeasurementUnit(code, command.Name, command.Symbol, command.SortOrder);
            context.MeasurementUnits.Add(entity);
        }
        else
        {
            entity.UpdateMeasurement(command.Name, command.Symbol, command.SortOrder, command.IsActive);
        }

        await context.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    private async Task<Result<int>> SaveComplaintStatus(SaveMasterDataCommand command, string code,
        CancellationToken cancellationToken)
    {
        ComplaintStatus? entity = command.Id.HasValue ? await context.ComplaintStatuses.SingleOrDefaultAsync(
            x => x.Id == command.Id, cancellationToken) : null;
        if (command.Id.HasValue && entity is null)
        {
            return NotFound(command.Id.Value);
        }

        if (entity is null)
        {
            if (await context.ComplaintStatuses.AnyAsync(x => x.Code == code, cancellationToken))
            {
                return Duplicate();
            }

            entity = new ComplaintStatus(code, command.Name, command.SortOrder, command.IsFinal ?? false);
            context.ComplaintStatuses.Add(entity);
        }
        else
        {
            entity.Update(command.Name, command.SortOrder, command.IsFinal ?? false, command.IsActive);
        }

        await context.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    private async Task<Result<int>> SavePurchaseStatus(SaveMasterDataCommand command, string code,
        CancellationToken cancellationToken)
    {
        PurchaseStatus? entity = command.Id.HasValue ? await context.PurchaseStatuses.SingleOrDefaultAsync(
            x => x.Id == command.Id, cancellationToken) : null;
        if (command.Id.HasValue && entity is null)
        {
            return NotFound(command.Id.Value);
        }

        if (entity is null)
        {
            if (await context.PurchaseStatuses.AnyAsync(x => x.Code == code, cancellationToken))
            {
                return Duplicate();
            }

            entity = new PurchaseStatus(code, command.Name, command.SortOrder);
            context.PurchaseStatuses.Add(entity);
        }
        else
        {
            entity.Update(command.Name, command.SortOrder, command.IsActive);
        }

        await context.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    private static Result<int> Duplicate() => Result.Failure<int>(Error.Conflict(
        "MasterData.DuplicateCode", "Ya existe un registro con ese código."));
    private static Result<int> NotFound(int id) => Result.Failure<int>(Error.NotFound(
        "MasterData.NotFound", $"El registro '{id}' no existe."));
    private static bool IsProtected(string catalog) => catalog is "gem-configurations" or "weight-units"
        or "material-types" or "complaint-statuses" or "purchase-statuses"
        or "manufacturing-statuses" or "electronic-invoice-statuses";

    private async Task<Result<int>> SaveManufacturingStatus(SaveMasterDataCommand command,
        CancellationToken cancellationToken)
    {
        ManufacturingStatusDefinition? entity = await context.ManufacturingStatuses
            .SingleOrDefaultAsync(x => x.Id == command.Id, cancellationToken);
        if (entity is null)
        {
            return NotFound(command.Id!.Value);
        }

        entity.Update(command.Name, command.SortOrder, true);
        await context.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    private async Task<Result<int>> SaveElectronicInvoiceStatus(SaveMasterDataCommand command,
        CancellationToken cancellationToken)
    {
        ElectronicInvoiceStatus? entity = await context.ElectronicInvoiceStatuses
            .SingleOrDefaultAsync(x => x.Id == command.Id, cancellationToken);
        if (entity is null)
        {
            return NotFound(command.Id!.Value);
        }

        entity.Update(command.Name, command.SortOrder, true);
        await context.SaveChangesAsync(cancellationToken);
        return entity.Id;
    }

    private static Result<int> InvalidExtra() => Result.Failure<int>(Error.Problem(
        "MasterData.InvalidData", "Completa los datos específicos del catálogo."));
}
