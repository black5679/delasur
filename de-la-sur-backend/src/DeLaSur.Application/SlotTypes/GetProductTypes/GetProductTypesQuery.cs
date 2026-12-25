using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.SlotTypes.Get;

public sealed record GetProductTypesQuery : IQuery<IReadOnlyList<ProductTypeResponse>>;
