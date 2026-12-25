using DeLaSur.Domain.Purchasing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Purchasing;

internal sealed class PurchaseStatusConfiguration : IEntityTypeConfiguration<PurchaseStatus>
{
    public void Configure(EntityTypeBuilder<PurchaseStatus> builder)
    {
        builder.Property(x => x.Code).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.HasAlternateKey(x => x.Code);
        builder.HasData(
            new { Id = 1, Code = "Pending", Name = "Pendiente", SortOrder = 1, IsActive = true },
            new { Id = 2, Code = "Confirmed", Name = "Confirmada", SortOrder = 2, IsActive = true },
            new { Id = 3, Code = "Received", Name = "Recibida", SortOrder = 3, IsActive = true },
            new { Id = 4, Code = "Cancelled", Name = "Cancelada", SortOrder = 4, IsActive = true });
    }
}