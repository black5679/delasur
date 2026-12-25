using DeLaSur.Domain.RawMaterials;
using DeLaSur.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.RawMaterials;

internal sealed class MetalConfiguration : IEntityTypeConfiguration<Metal>
{
    public void Configure(EntityTypeBuilder<Metal> builder)
    {
        builder.HasOne(p => p.Item).WithMany().HasForeignKey(p => p.ItemId);
        builder.HasOne(p => p.Color).WithMany().HasForeignKey(p => p.ColorId);
        builder.HasOne(p => p.Purity).WithMany().HasForeignKey(p => p.PurityId);
        builder.HasOne(p => p.MetalSubcategory).WithMany(p => p.Metals).HasForeignKey(p => p.MetalSubcategoryId).OnDelete(DeleteBehavior.Restrict);
    }
}
