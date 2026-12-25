using DeLaSur.Domain.Complaints;
using Xunit;

namespace DeLaSur.Domain.Tests;

public sealed class ComplaintTests
{
    [Fact]
    public void Complaint_should_normalize_consumer_data_and_start_pending()
    {
        var complaint = new Complaint("  Ana Pérez ", " dni ", " 12345678 ", " Lima ", " 999999999 ",
            " ana@example.com ", false, null, null, null, null, "Product", "Anillo", 100, "Claim",
            "El producto llegó dañado", "Solicito el cambio");

        Assert.Equal("Ana Pérez", complaint.ConsumerName);
        Assert.Equal("DNI", complaint.DocumentType);
        Assert.Equal("12345678", complaint.DocumentNumber);
        Assert.Equal("Pending", complaint.Status);
        Assert.True(complaint.IsActive);
    }

    [Fact]
    public void Respond_should_store_provider_action_and_close_the_complaint()
    {
        var complaint = new Complaint("Ana Pérez", "DNI", "12345678", "Lima", "999999999",
            "ana@example.com", false, null, null, null, null, "Product", "Anillo", null, "Claim",
            "El producto llegó dañado", "Solicito el cambio");

        complaint.Respond("  Se aprobó el cambio. ");

        Assert.Equal("Answered", complaint.Status);
        Assert.Equal("Se aprobó el cambio.", complaint.ProviderResponse);
        Assert.NotNull(complaint.RespondedAt);
    }
}
