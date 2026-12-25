using DeLaSur.Domain.Pricing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Pricing;

internal sealed class ItemStockPriceConfiguration : IEntityTypeConfiguration<ItemStockPrice>
{
    public void Configure(EntityTypeBuilder<ItemStockPrice> builder)
    {
        builder.Property(price => price.Amount).HasPrecision(18, 2);
        builder.Property(price => price.Currency).IsRequired().HasMaxLength(3);
        builder.HasOne(price => price.ItemStock).WithMany().HasForeignKey(price => price.ItemStockId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(price => price.ItemStockId).IsUnique();
        builder.HasOne(price => price.CurrencyType).WithMany().HasForeignKey(price => price.Currency)
            .HasPrincipalKey(currency => currency.Code).OnDelete(DeleteBehavior.Restrict);
    }
}
