using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.RawMaterials.GetGems;

public sealed record GetGemsQuery : IQuery<IReadOnlyList<GetGemsResponse>>;
