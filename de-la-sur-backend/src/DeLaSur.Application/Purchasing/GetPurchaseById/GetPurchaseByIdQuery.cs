using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Purchasing.Get;

public sealed record GetPurchaseByIdQuery(int PurchaseId) : IQuery<GetPurchaseByIdResponse>;
