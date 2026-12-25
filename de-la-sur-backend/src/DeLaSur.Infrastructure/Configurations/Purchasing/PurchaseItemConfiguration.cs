using DeLaSur.Domain.Purchasing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Purchasing;

internal sealed class PurchaseItemConfiguration : IEntityTypeConfiguration<PurchaseItem>
{
    public void Configure(EntityTypeBuilder<PurchaseItem> builder)
    {
        builder.HasOne(p => p.Item).WithMany().HasForeignKey(p => p.ItemId);
        builder.HasOne(p => p.MeasurementUnit).WithMany().HasForeignKey(p => p.MeasurementUnitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
