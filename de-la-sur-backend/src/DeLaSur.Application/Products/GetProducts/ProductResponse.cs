using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Products;

public sealed record ProductResponse(
    int Id,
    int ItemId,
    int ProductTypeId,
    string ProductTypeName,
    string Name,
    string Sku,
    string? Collection,
    string? Subtype,
    string GemConfiguration,
    string? Description,
    bool IsActive,
    int AvailableQuantity,
    IReadOnlyCollection<ProductMaterialResponse> Materials,
    IReadOnlyCollection<ProductImageResponse> Images);
