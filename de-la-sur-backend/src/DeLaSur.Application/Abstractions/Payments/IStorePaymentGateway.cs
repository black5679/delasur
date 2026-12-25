using DeLaSur.SharedKernel;

namespace DeLaSur.Application.Abstractions.Payments;

public interface IStorePaymentGateway
{
    bool Enabled { get; }
    bool IsConfigured { get; }
    Task<Result<PaymentSession>> CreateSessionAsync(PaymentSessionRequest request, CancellationToken cancellationToken);
    bool IsValidSignature(string payload, string signature);
    Result<PaymentReceipt> ReadReceipt(string payload);
}

public sealed record PaymentBilling(int InvoiceType, string CustomerDocumentNumber, string PhoneNumber,
    string Street, string City, string State, string PostalCode);
public sealed record PaymentSessionRequest(string TransactionId, decimal Amount, string Currency,
    int CustomerId, string FirstName, string LastName, string Email, PaymentBilling Billing);
public sealed record PaymentSession(string? Authorization, string PublicKey, Uri SdkUrl, object Config);
public sealed record PaymentReceipt(decimal Amount, string Currency);
