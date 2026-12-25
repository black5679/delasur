using DeLaSur.Domain.Billing;
using DeLaSur.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Billing;

internal sealed class ElectronicInvoiceConfiguration : IEntityTypeConfiguration<ElectronicInvoice>
{
    public void Configure(EntityTypeBuilder<ElectronicInvoice> builder)
    {
        builder.HasOne<Sale>().WithMany().HasForeignKey(invoice => invoice.SaleId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(invoice => invoice.Type).HasConversion<string>().HasMaxLength(20);
        builder.Ignore(invoice => invoice.Status);
        builder.HasOne(invoice => invoice.StatusDefinition)
            .WithMany()
            .HasForeignKey(invoice => invoice.StatusId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.Property(invoice => invoice.Series).IsRequired().HasMaxLength(4);
        builder.Property(invoice => invoice.CustomerDocumentNumber).IsRequired().HasMaxLength(15);
        builder.Property(invoice => invoice.CustomerName).IsRequired().HasMaxLength(200);
        builder.Property(invoice => invoice.Total).HasPrecision(18, 2);
        builder.Property(invoice => invoice.TaxTotal).HasPrecision(18, 2);
        builder.Property(invoice => invoice.ProviderMessage).IsRequired().HasMaxLength(500);
        builder.Property(invoice => invoice.ProviderDocumentReference).HasMaxLength(500);
        builder.HasIndex(invoice => new { invoice.Series, invoice.Number }).IsUnique();
    }
}

internal sealed class ElectronicInvoiceStatusConfiguration : IEntityTypeConfiguration<ElectronicInvoiceStatus>
{
    public void Configure(EntityTypeBuilder<ElectronicInvoiceStatus> builder)
    {
        builder.Property(status => status.Code).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(status => status.Name).HasMaxLength(100).IsRequired();
        builder.HasAlternateKey(status => status.Code);
        builder.HasData(
            new { Id = 1, Code = ElectronicInvoiceStatusCode.Pending, Name = "Pendiente", SortOrder = 1, IsActive = true },
            new { Id = 2, Code = ElectronicInvoiceStatusCode.Processing, Name = "Procesando", SortOrder = 2, IsActive = true },
            new { Id = 3, Code = ElectronicInvoiceStatusCode.Accepted, Name = "Aceptado", SortOrder = 3, IsActive = true },
            new { Id = 4, Code = ElectronicInvoiceStatusCode.Rejected, Name = "Rechazado", SortOrder = 4, IsActive = true });
    }
}