using DeLaSur.SharedKernel;
using DeLaSur.Domain.ReferenceData;

namespace DeLaSur.Domain.Sales;

public sealed class SalePaymentAttempt : AuditableEntity
{
    public string TransactionId { get; private set; } = null!;
    public int UserId { get; private set; }
    public int InvoiceType { get; private set; }
    public string CustomerDocumentNumber { get; private set; } = null!;
    public string CustomerName { get; private set; } = null!;
    public string ItemsJson { get; private set; } = null!;
    public decimal Amount { get; private set; }
    public string Currency { get; private set; } = null!;
    public Currency? CurrencyType { get; }
    public bool IsCompleted { get; private set; }

    public SalePaymentAttempt() { }

    public SalePaymentAttempt(string transactionId, int userId, int invoiceType, string customerDocumentNumber,
        string customerName, string itemsJson, decimal amount, string currency)
    {
        TransactionId = transactionId;
        UserId = userId;
        InvoiceType = invoiceType;
        CustomerDocumentNumber = customerDocumentNumber;
        CustomerName = customerName;
        ItemsJson = itemsJson;
        Amount = amount;
        Currency = currency;
    }

    public void MarkCompleted() => IsCompleted = true;
}
