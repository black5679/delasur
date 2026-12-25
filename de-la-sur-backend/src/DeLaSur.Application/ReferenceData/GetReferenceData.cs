using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.ReferenceData;

public sealed record ReferenceOption(string Code, string Name);
public sealed record ProductSubtypeOption(string Code, string Name, int ProductTypeId);
public sealed record MeasurementUnitOption(int Id, string Code, string Name, string Symbol);

