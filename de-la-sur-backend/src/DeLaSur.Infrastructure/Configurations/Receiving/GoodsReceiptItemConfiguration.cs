using DeLaSur.Domain.Receiving;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Receiving;

internal sealed class GoodsReceiptItemConfiguration : IEntityTypeConfiguration<GoodsReceiptItem>
{
    public void Configure(EntityTypeBuilder<GoodsReceiptItem> builder)
    {
        builder.HasOne(p => p.Item).WithMany().HasForeignKey(p => p.ItemId);
        builder.HasOne(p => p.MeasurementUnit).WithMany().HasForeignKey(p => p.MeasurementUnitId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
