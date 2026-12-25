using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Catalog.Get;

public sealed record GetProductCatalogQuery : IQuery<IReadOnlyList<GetCatalogResponse>>;
