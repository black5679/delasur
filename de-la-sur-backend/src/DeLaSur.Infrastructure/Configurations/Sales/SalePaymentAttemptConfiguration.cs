using DeLaSur.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Sales;

internal sealed class SalePaymentAttemptConfiguration : IEntityTypeConfiguration<SalePaymentAttempt>
{
    public void Configure(EntityTypeBuilder<SalePaymentAttempt> builder)
    {
        builder.Property(value => value.TransactionId).HasMaxLength(40).IsRequired();
        builder.HasIndex(value => value.TransactionId).IsUnique();
        builder.Property(value => value.CustomerDocumentNumber).HasMaxLength(15).IsRequired();
        builder.Property(value => value.CustomerName).HasMaxLength(200).IsRequired();
        builder.Property(value => value.ItemsJson).HasMaxLength(4000).IsRequired();
        builder.Property(value => value.Amount).HasPrecision(18, 2);
        builder.Property(value => value.Currency).HasMaxLength(3).IsRequired();
        builder.HasOne(value => value.CurrencyType).WithMany().HasForeignKey(value => value.Currency)
            .HasPrincipalKey(currency => currency.Code).OnDelete(DeleteBehavior.Restrict);
    }
}
