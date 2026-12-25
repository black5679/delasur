using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Suppliers;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Suppliers;

public sealed record CreateSupplierCommand(string Name, string DocumentType, string DocumentNumber,
    string? ContactName, string? Email, string? Phone, string? Address, string? Notes) : ICommand<int>;
