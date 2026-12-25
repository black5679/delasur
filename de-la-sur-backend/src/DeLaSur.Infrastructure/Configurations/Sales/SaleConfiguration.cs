using DeLaSur.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Sales;

internal sealed class SaleConfiguration : IEntityTypeConfiguration<Sale>
{
    public void Configure(EntityTypeBuilder<Sale> builder)
    {
        builder.Property(sale => sale.CustomerDocumentNumber).IsRequired().HasMaxLength(15);
        builder.Property(sale => sale.CustomerName).IsRequired().HasMaxLength(200);
        builder.Property(sale => sale.Subtotal).HasPrecision(18, 2);
        builder.Property(sale => sale.TaxTotal).HasPrecision(18, 2);
        builder.Property(sale => sale.Total).HasPrecision(18, 2);
        builder.Property(sale => sale.PaymentReference).HasMaxLength(255);
        builder.HasIndex(sale => sale.PaymentReference).IsUnique().HasFilter("[PaymentReference] IS NOT NULL");
        builder.HasMany(sale => sale.Items).WithOne(item => item.Sale).HasForeignKey(item => item.SaleId);
    }
}
