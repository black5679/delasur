using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Catalog.Get;

public sealed record GetCatalogQuery : IQuery<IReadOnlyList<GetCatalogResponse>>;
