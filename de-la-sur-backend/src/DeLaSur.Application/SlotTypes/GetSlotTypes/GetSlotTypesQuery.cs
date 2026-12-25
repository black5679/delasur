using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.SlotTypes.Get;

public sealed record GetSlotTypesQuery : IQuery<IReadOnlyList<SlotTypeResponse>>;
