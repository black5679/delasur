using DeLaSur.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Products;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasOne(p => p.Item).WithMany().HasForeignKey(p => p.ItemId);
        builder.HasOne(p => p.ProductType).WithMany().HasForeignKey(p => p.ProductTypeId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(p => p.Materials).WithOne(x => x.Product).HasForeignKey(x => x.ProductId);
        builder.Property(p => p.Sku).HasMaxLength(50).IsRequired();
        builder.Property(p => p.Collection).HasMaxLength(100);
        builder.Property(p => p.Subtype).HasMaxLength(50);
        builder.Property(p => p.GemConfiguration).HasMaxLength(30).IsRequired();
        builder.HasOne(p => p.ProductCollection).WithMany().HasForeignKey(p => p.Collection)
            .HasPrincipalKey(x => x.Code).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(p => p.ProductSubtype).WithMany().HasForeignKey(p => p.Subtype)
            .HasPrincipalKey(x => x.Code).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(p => p.GemConfigurationType).WithMany().HasForeignKey(p => p.GemConfiguration)
            .HasPrincipalKey(x => x.Code).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(p => p.Sku).IsUnique();
    }
}
