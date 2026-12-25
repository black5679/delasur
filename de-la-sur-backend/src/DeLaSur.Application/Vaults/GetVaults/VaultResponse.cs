using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Inventory;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Vaults;

public sealed record VaultResponse(int Id, int VaultTypeId, string VaultTypeCode, string VaultTypeName,
    string Name, bool IsActive, int AvailableQuantity, int StockVariants);
