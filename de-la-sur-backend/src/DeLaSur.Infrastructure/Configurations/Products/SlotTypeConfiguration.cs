using DeLaSur.Domain.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Products;

internal sealed class SlotTypeConfiguration : IEntityTypeConfiguration<SlotType>
{
    public void Configure(EntityTypeBuilder<SlotType> builder)
    {
        builder.Property(x => x.Code).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.Property(x => x.MaterialType).HasMaxLength(10).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasOne(x => x.MaterialTypeReference).WithMany().HasForeignKey(x => x.MaterialType)
            .HasPrincipalKey(type => type.Code).OnDelete(DeleteBehavior.Restrict);
    }
}
