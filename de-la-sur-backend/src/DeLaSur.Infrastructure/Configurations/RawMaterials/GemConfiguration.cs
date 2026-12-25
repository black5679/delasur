using DeLaSur.Domain.RawMaterials;
using DeLaSur.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.RawMaterials;

internal sealed class GemConfiguration : IEntityTypeConfiguration<Gem>
{
    public void Configure(EntityTypeBuilder<Gem> builder)
    {
        builder.HasOne(p => p.Item).WithMany().HasForeignKey(p => p.ItemId);
        builder.HasOne(p => p.Clarity).WithMany().HasForeignKey(p => p.ClarityId);
        builder.HasOne(p => p.Color).WithMany().HasForeignKey(p => p.ColorId);
        builder.HasOne(p => p.Cut).WithMany().HasForeignKey(p => p.CutId);
        builder.HasOne(p => p.GemSubcategory).WithMany().HasForeignKey(p => p.GemSubcategoryId);
    }
}
