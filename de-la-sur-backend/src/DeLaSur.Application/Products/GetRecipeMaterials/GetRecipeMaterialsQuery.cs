using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Products;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Products;

public sealed record GetRecipeMaterialsQuery : IQuery<IReadOnlyList<RecipeMaterialResponse>>;
