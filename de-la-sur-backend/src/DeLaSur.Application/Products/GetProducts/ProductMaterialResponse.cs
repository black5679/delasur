using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Products;

public sealed record ProductMaterialResponse(
    int ItemId, string Name, int Quantity, int SlotTypeId, string SlotTypeName,
    string SlotName, decimal EstimatedWeight, string WeightUnit,
    decimal WastePercentage, bool IsRequired, string? Position,
    string? Shape, decimal? Length, decimal? Width);
