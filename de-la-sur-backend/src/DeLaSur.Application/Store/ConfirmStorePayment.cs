using System.Text.Json;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Application.Abstractions.Payments;
using DeLaSur.Application.Sales.Register;
using DeLaSur.Domain.Billing;
using DeLaSur.Domain.Sales;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Store;

public sealed record ConfirmStorePaymentCommand(string Code, string PayloadHttp, string Signature, string TransactionId) : ICommand<PaymentNotificationResponse>;
public sealed record PaymentNotificationResponse(bool Received, int SaleId);

internal sealed class ConfirmStorePaymentCommandHandler(IApplicationDbContext context,
    ICommandHandler<RegisterSaleCommand, RegisterSaleResponse> handler, IStorePaymentGateway gateway)
    : ICommandHandler<ConfirmStorePaymentCommand, PaymentNotificationResponse>
{
    public async Task<Result<PaymentNotificationResponse>> Handle(ConfirmStorePaymentCommand result, CancellationToken cancellationToken)
    {
        if (result.Code != "00" || string.IsNullOrWhiteSpace(result.PayloadHttp) || !gateway.IsValidSignature(result.PayloadHttp, result.Signature))
        {
            return Result.Failure<PaymentNotificationResponse>(Error.Problem("Store.InvalidPaymentSignature", "Respuesta de Izipay inválida."));
        }
        SalePaymentAttempt? attempt = await context.SalePaymentAttempts
            .SingleOrDefaultAsync(value => value.TransactionId == result.TransactionId, cancellationToken);
        if (attempt is null)
        {
            return Result.Failure<PaymentNotificationResponse>(Error.NotFound("Store.CheckoutNotFound", "Operación no encontrada."));
        }

        Result<PaymentReceipt> receipt = gateway.ReadReceipt(result.PayloadHttp);
        if (receipt.IsFailure)
        {
            return Result.Failure<PaymentNotificationResponse>(receipt.Error);
        }
        if (receipt.Value.Amount != attempt.Amount || !string.Equals(receipt.Value.Currency, attempt.Currency, StringComparison.OrdinalIgnoreCase))
        {
            return Result.Failure<PaymentNotificationResponse>(Error.Problem("Store.PaymentMismatch", "El monto o comercio de la operación no coincide."));
        }

        List<PaymentItem> items = JsonSerializer.Deserialize<List<PaymentItem>>(attempt.ItemsJson) ?? [];
        var command = new RegisterSaleCommand((ElectronicInvoiceType)attempt.InvoiceType,
            attempt.InvoiceType == 1 ? "F001" : "B001", 0, attempt.CustomerDocumentNumber, attempt.CustomerName,
            items.Select(item => new RegisterSaleItemCommand(item.ItemStockId, item.Quantity)).ToList(), $"IZIPAY:{attempt.TransactionId}");
        Result<RegisterSaleResponse> saleResult = await handler.Handle(command, cancellationToken);
        if (saleResult.IsFailure)
        {
            return Result.Failure<PaymentNotificationResponse>(Error.Conflict("Store.SaleFailed", saleResult.Error.Description));
        }

        if (!attempt.IsCompleted)
        {
            attempt.MarkCompleted();
            await context.SaveChangesAsync(cancellationToken);
        }

        return new PaymentNotificationResponse(true, saleResult.Value.Id);
    }
    private sealed record PaymentItem(int ItemStockId, int Quantity);
}
