using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Catalog.Get;

public sealed record GetGemCatalogQuery : IQuery<IReadOnlyList<GetCatalogResponse>>;
