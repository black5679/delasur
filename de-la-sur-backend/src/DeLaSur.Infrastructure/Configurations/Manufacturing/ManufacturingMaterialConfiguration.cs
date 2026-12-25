using DeLaSur.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Manufacturing;

internal sealed class ManufacturingMaterialConfiguration : IEntityTypeConfiguration<ManufacturingMaterial>
{
    public void Configure(EntityTypeBuilder<ManufacturingMaterial> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.HasOne(x => x.ItemStock).WithMany().HasForeignKey(x => x.ItemStockId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.ManufacturingOrderId, x.ItemStockId }).IsUnique();
    }
}
