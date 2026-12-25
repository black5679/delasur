using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Manufacturing.Get;

namespace DeLaSur.Application.Manufacturing.GetById;

public sealed record GetManufacturingOrderByIdQuery(int Id) : IQuery<ManufacturingOrderResponse>;
