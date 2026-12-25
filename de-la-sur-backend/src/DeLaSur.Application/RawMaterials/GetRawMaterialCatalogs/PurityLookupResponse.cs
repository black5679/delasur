using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.RawMaterials;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.RawMaterials.Get;

public sealed record PurityLookupResponse(int Id, int MetalSubcategoryId, string Code, string Name);
