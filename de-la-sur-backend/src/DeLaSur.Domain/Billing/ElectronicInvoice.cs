using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Billing;

public sealed class ElectronicInvoice : AuditableEntity
{
    public int? SaleId { get; private set; }
    public ElectronicInvoiceType Type { get; private set; }
    public string Series { get; private set; } = null!;
    public int Number { get; private set; }
    public string CustomerDocumentNumber { get; private set; } = null!;
    public string CustomerName { get; private set; } = null!;
    public decimal Total { get; private set; }
    public decimal TaxTotal { get; private set; }
    public int StatusId { get; private set; }
    public ElectronicInvoiceStatusCode Status => StatusId switch
    {
        1 => ElectronicInvoiceStatusCode.Pending,
        2 => ElectronicInvoiceStatusCode.Processing,
        3 => ElectronicInvoiceStatusCode.Accepted,
        4 => ElectronicInvoiceStatusCode.Rejected,
        _ => throw new InvalidOperationException($"Unknown electronic invoice status Id '{StatusId}'.")
    };
    public ElectronicInvoiceStatus? StatusDefinition { get; }
    public string ProviderMessage { get; private set; } = null!;
    public string? ProviderDocumentReference { get; private set; }

    public ElectronicInvoice() { }

    public ElectronicInvoice(
        ElectronicInvoiceType type,
        string series,
        int number,
        string customerDocumentNumber,
        string customerName,
        decimal total,
        decimal taxTotal,
        ElectronicInvoiceStatusCode status,
        string providerMessage,
        string? providerDocumentReference,
        int? saleId = null)
    {
        SaleId = saleId;
        Type = type;
        Series = series;
        Number = number;
        CustomerDocumentNumber = customerDocumentNumber;
        CustomerName = customerName;
        Total = total;
        TaxTotal = taxTotal;
        StatusId = GetStatusId(status);
        ProviderMessage = providerMessage;
        ProviderDocumentReference = providerDocumentReference;
    }

    public void MarkProcessing() => StatusId = GetStatusId(ElectronicInvoiceStatusCode.Processing);

    public void MarkPending(string message)
    {
        StatusId = GetStatusId(ElectronicInvoiceStatusCode.Pending);
        ProviderMessage = message;
    }

    public void SetSubmission(ElectronicInvoiceStatusCode status, string message, string? documentReference)
    {
        StatusId = GetStatusId(status);
        ProviderMessage = message;
        ProviderDocumentReference = documentReference;
    }

    public static int GetStatusId(ElectronicInvoiceStatusCode status) => status switch
    {
        ElectronicInvoiceStatusCode.Pending => 1,
        ElectronicInvoiceStatusCode.Processing => 2,
        ElectronicInvoiceStatusCode.Accepted => 3,
        ElectronicInvoiceStatusCode.Rejected => 4,
        _ => throw new ArgumentOutOfRangeException(nameof(status))
    };
}