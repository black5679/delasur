using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Products;

public sealed record UpdateProductCommand(
    int Id,
    string Name,
    string Sku,
    int ProductTypeId,
    string? Collection,
    string? Subtype,
    string GemConfiguration,
    string? Description,
    bool IsActive,
    List<ProductMaterialInput> Materials) : ICommand;
