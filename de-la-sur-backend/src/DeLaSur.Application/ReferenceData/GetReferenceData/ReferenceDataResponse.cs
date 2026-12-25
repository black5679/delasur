using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.ReferenceData;

public sealed record ReferenceDataResponse(IReadOnlyList<ReferenceOption> IdentityDocumentTypes,
    IReadOnlyList<ReferenceOption> VoucherTypes, IReadOnlyList<ReferenceOption> Currencies,
    IReadOnlyList<ReferenceOption> PaymentTerms, IReadOnlyList<ReferenceOption> ComplaintStatuses,
    IReadOnlyList<ReferenceOption> ProductCollections, IReadOnlyList<ProductSubtypeOption> ProductSubtypes,
    IReadOnlyList<ReferenceOption> GemConfigurations, IReadOnlyList<ReferenceOption> WeightUnits,
    IReadOnlyList<ReferenceOption> MaterialShapes, IReadOnlyList<ReferenceOption> MaterialPositions,
    IReadOnlyList<ReferenceOption> MaterialTypes, IReadOnlyList<MeasurementUnitOption> MeasurementUnits);
