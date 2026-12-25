using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Purchasing.Get;

public sealed record PurchaseStatusResponse(int Id, string Code, string Name, int SortOrder);
