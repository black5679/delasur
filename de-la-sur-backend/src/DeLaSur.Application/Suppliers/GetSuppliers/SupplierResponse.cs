using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Suppliers;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Suppliers;

public sealed record SupplierResponse(int Id, string Name, string DocumentType, string DocumentNumber,
    string? ContactName, string? Email, string? Phone, string? Address, string? Notes, bool IsActive);
