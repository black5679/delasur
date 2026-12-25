using DeLaSur.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Sales;

internal sealed class SaleItemConfiguration : IEntityTypeConfiguration<SaleItem>
{
    public void Configure(EntityTypeBuilder<SaleItem> builder)
    {
        builder.Property(item => item.Name).IsRequired().HasMaxLength(100);
        builder.Property(item => item.UnitPrice).HasPrecision(18, 2);
        builder.Property(item => item.Subtotal).HasPrecision(18, 2);
        builder.HasOne(item => item.ItemStock).WithMany().HasForeignKey(item => item.ItemStockId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(item => item.Item).WithMany().HasForeignKey(item => item.ItemId).OnDelete(DeleteBehavior.Restrict);
    }
}
