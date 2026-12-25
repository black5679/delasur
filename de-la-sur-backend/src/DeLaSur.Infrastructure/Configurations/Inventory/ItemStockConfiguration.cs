using DeLaSur.Domain.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Inventory;

internal sealed class ItemStockConfiguration : IEntityTypeConfiguration<ItemStock>
{
    public void Configure(EntityTypeBuilder<ItemStock> builder)
    {
        builder.HasOne(p => p.Item).WithMany().HasForeignKey(p => p.ItemId);
        builder.HasOne(p => p.Vault).WithMany(p => p.ItemStocks).HasForeignKey(p => p.VaultId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(p => p.Name).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Length).IsRequired().HasPrecision(10, 2);
        builder.Property(p => p.Width).IsRequired().HasPrecision(10, 2);
        builder.Property(p => p.Height).IsRequired().HasPrecision(10, 2);
        builder.Property(p => p.Carat).IsRequired().HasPrecision(10, 2);
        builder.Property(p => p.RowVersion).IsRowVersion();

        builder.HasIndex(p => new { p.ItemId, p.VaultId, p.Length, p.Width, p.Height, p.Carat })
            .IsUnique();
    }
}
