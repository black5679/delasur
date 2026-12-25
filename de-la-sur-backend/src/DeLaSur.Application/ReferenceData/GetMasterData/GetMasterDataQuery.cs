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

public sealed record GetMasterDataQuery(string Catalog) : IQuery<IReadOnlyList<MasterDataItemResponse>>;
