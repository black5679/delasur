using DeLaSur.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Products;

internal sealed class ProductMaterialConfiguration : IEntityTypeConfiguration<ProductMaterial>
{
    public void Configure(EntityTypeBuilder<ProductMaterial> builder)
    {
        builder.HasOne(x => x.Item).WithMany().HasForeignKey(x => x.ItemId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.SlotType).WithMany().HasForeignKey(x => x.SlotTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.SlotName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.EstimatedWeight).HasPrecision(12, 3);
        builder.Property(x => x.WeightUnit).HasMaxLength(10).IsRequired();
        builder.Property(x => x.WastePercentage).HasPrecision(5, 2);
        builder.Property(x => x.Position).HasMaxLength(100);
        builder.Property(x => x.Shape).HasMaxLength(50);
        builder.Property(x => x.Length).HasPrecision(10, 2);
        builder.Property(x => x.Width).HasPrecision(10, 2);
        builder.HasOne(x => x.WeightUnitType).WithMany().HasForeignKey(x => x.WeightUnit)
            .HasPrincipalKey(unit => unit.Code).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.MaterialPosition).WithMany().HasForeignKey(x => x.Position)
            .HasPrincipalKey(position => position.Code).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.MaterialShape).WithMany().HasForeignKey(x => x.Shape)
            .HasPrincipalKey(shape => shape.Code).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.ProductId, x.ItemId });
    }
}
