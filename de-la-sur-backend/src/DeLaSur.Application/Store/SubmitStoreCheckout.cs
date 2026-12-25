using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Abstractions.Payments;
using DeLaSur.Application.Sales.Register;
using DeLaSur.Application.Sales.StoreCheckout;
using DeLaSur.Domain.Billing;
using DeLaSur.SharedKernel;

namespace DeLaSur.Application.Store;

public sealed record SubmitStoreCheckoutCommand(CreateCheckoutCommand Checkout) : ICommand<StoreCheckoutResponse>;
public sealed record StoreCheckoutResponse(PaymentSession? Payment, RegisterSaleResponse? Sale);

internal sealed class SubmitStoreCheckoutCommandHandler(
    IStoreCheckoutSettings settings,
    ICommandHandler<CreateCheckoutCommand, PaymentSession> paymentHandler,
    ICommandHandler<StoreCheckoutCommand, RegisterSaleResponse> saleHandler)
    : ICommandHandler<SubmitStoreCheckoutCommand, StoreCheckoutResponse>
{
    public async Task<Result<StoreCheckoutResponse>> Handle(SubmitStoreCheckoutCommand command, CancellationToken cancellationToken)
    {
        CreateCheckoutCommand request = command.Checkout;
        if (!settings.BypassPaymentGateway)
        {
            Result<PaymentSession> payment = await paymentHandler.Handle(request, cancellationToken);
            return payment.IsSuccess ? new StoreCheckoutResponse(payment.Value, null)
                : Result.Failure<StoreCheckoutResponse>(payment.Error);
        }

        if (!CreateCheckoutCommandHandler.IsValidRequest(request))
        {
            return Result.Failure<StoreCheckoutResponse>(Error.Problem("Store.InvalidCheckout", "Los datos de la compra no son válidos."));
        }

        Result<RegisterSaleResponse> sale = await saleHandler.Handle(new StoreCheckoutCommand(
            (ElectronicInvoiceType)request.InvoiceType, request.CustomerDocumentNumber,
            request.Items.Select(item => new StoreCheckoutItemCommand(item.ItemStockId, item.Quantity)).ToList()), cancellationToken);
        return sale.IsSuccess ? new StoreCheckoutResponse(null, sale.Value)
            : Result.Failure<StoreCheckoutResponse>(sale.Error);
    }
}
