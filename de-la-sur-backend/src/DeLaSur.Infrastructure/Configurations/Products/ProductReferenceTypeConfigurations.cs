using DeLaSur.Domain.Products;
using DeLaSur.Infrastructure.Configurations.ReferenceData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Products;

internal sealed class ProductCollectionConfiguration : ReferenceTypeConfiguration<ProductCollection>
{
    public override void Configure(EntityTypeBuilder<ProductCollection> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.Code).HasMaxLength(100);
        builder.HasData(
            new { Id = 1, Code = "NOVIAS", Name = "Novias", SortOrder = 1, IsActive = true },
            new { Id = 2, Code = "CLASICOS", Name = "Clásicos", SortOrder = 2, IsActive = true },
            new { Id = 3, Code = "MINIMALISTA", Name = "Minimalista", SortOrder = 3, IsActive = true },
            new { Id = 4, Code = "ELEGANCIA", Name = "Elegancia", SortOrder = 4, IsActive = true },
            new { Id = 5, Code = "CELEBRACIONES", Name = "Celebraciones", SortOrder = 5, IsActive = true },
            new { Id = 6, Code = "TEMPORADA", Name = "Temporada", SortOrder = 6, IsActive = true });
    }
}

internal sealed class ProductSubtypeConfiguration : ReferenceTypeConfiguration<ProductSubtype>
{
    public override void Configure(EntityTypeBuilder<ProductSubtype> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.HasOne(x => x.ProductType).WithMany().HasForeignKey(x => x.ProductTypeId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class GemConfigurationTypeConfiguration : ReferenceTypeConfiguration<GemConfigurationType>
{
    public override void Configure(EntityTypeBuilder<GemConfigurationType> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.Code).HasMaxLength(30);
        builder.HasData(
            new { Id = 1, Code = "None", Name = "Sin gemas", SortOrder = 1, IsActive = true },
            new { Id = 2, Code = "Center", Name = "Gema central", SortOrder = 2, IsActive = true },
            new { Id = 3, Code = "Sides", Name = "Gemas laterales", SortOrder = 3, IsActive = true },
            new { Id = 4, Code = "CenterAndSides", Name = "Central y laterales", SortOrder = 4, IsActive = true });
    }
}

internal sealed class WeightUnitConfiguration : ReferenceTypeConfiguration<WeightUnit>
{
    public override void Configure(EntityTypeBuilder<WeightUnit> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.Code).HasMaxLength(10);
        builder.HasData(new { Id = 1, Code = "Gram", Name = "Gramo", SortOrder = 1, IsActive = true },
            new { Id = 2, Code = "Carat", Name = "Quilate", SortOrder = 2, IsActive = true });
    }
}

internal sealed class MaterialShapeConfiguration : ReferenceTypeConfiguration<MaterialShape>
{
    public override void Configure(EntityTypeBuilder<MaterialShape> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.Code).HasMaxLength(50);
        builder.HasData(
            new { Id = 1, Code = "Redonda", Name = "Redonda", SortOrder = 1, IsActive = true },
            new { Id = 2, Code = "Ovalada", Name = "Ovalada", SortOrder = 2, IsActive = true },
            new { Id = 3, Code = "Princesa", Name = "Princesa", SortOrder = 3, IsActive = true },
            new { Id = 4, Code = "Esmeralda", Name = "Esmeralda", SortOrder = 4, IsActive = true },
            new { Id = 5, Code = "Pera", Name = "Pera", SortOrder = 5, IsActive = true },
            new { Id = 6, Code = "Marquesa", Name = "Marquesa", SortOrder = 6, IsActive = true });
    }
}

internal sealed class MaterialPositionConfiguration : ReferenceTypeConfiguration<MaterialPosition>
{
    public override void Configure(EntityTypeBuilder<MaterialPosition> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.Code).HasMaxLength(100);
        builder.HasData(
            new { Id = 1, Code = "Centro", Name = "Centro", SortOrder = 1, IsActive = true },
            new { Id = 2, Code = "Lateral", Name = "Lateral", SortOrder = 2, IsActive = true },
            new { Id = 3, Code = "Estructura", Name = "Estructura", SortOrder = 3, IsActive = true });
    }
}
internal sealed class MaterialTypeConfiguration : ReferenceTypeConfiguration<MaterialType>
{
    public override void Configure(EntityTypeBuilder<MaterialType> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.Code).HasMaxLength(10);
        builder.HasData(new { Id = 1, Code = "Gem", Name = "Gema", SortOrder = 1, IsActive = true },
            new { Id = 2, Code = "Metal", Name = "Metal", SortOrder = 2, IsActive = true });
    }
}
