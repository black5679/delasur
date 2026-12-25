using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.RawMaterials;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.RawMaterials.Get;

public sealed record RawMaterialCatalogsResponse(
    IReadOnlyList<LookupResponse> Clarities,
    IReadOnlyList<ColorLookupResponse> Colors,
    IReadOnlyList<LookupResponse> Cuts,
    IReadOnlyList<LookupResponse> GemSubcategories,
    IReadOnlyList<LookupResponse> MetalSubcategories,
    IReadOnlyList<PurityLookupResponse> Purities);
