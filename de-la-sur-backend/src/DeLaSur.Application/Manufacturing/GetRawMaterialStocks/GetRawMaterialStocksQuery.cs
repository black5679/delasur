using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Manufacturing.GetMaterials;

public sealed record GetRawMaterialStocksQuery : IQuery<IReadOnlyList<RawMaterialStockResponse>>;
