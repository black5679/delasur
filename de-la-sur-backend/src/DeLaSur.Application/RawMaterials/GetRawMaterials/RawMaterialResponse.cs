using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.RawMaterials;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.RawMaterials.Get;

public sealed record RawMaterialResponse(
    int Id, int ItemId, string Type, string Name, string? Description, bool IsActive,
    string Classification, string Color, string Quality, int TotalStock,
    IReadOnlyList<RawMaterialStockResponse> Stocks);
