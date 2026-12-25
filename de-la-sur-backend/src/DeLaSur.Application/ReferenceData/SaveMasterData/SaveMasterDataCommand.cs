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

public sealed record SaveMasterDataCommand(string Catalog, int? Id, string Code, string Name, int SortOrder,
    bool IsActive, int? ParentId, string? Symbol, bool? IsFinal) : ICommand<int>;
