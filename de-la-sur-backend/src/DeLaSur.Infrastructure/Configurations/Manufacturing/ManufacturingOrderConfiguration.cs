using DeLaSur.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Manufacturing;

internal sealed class ManufacturingOrderConfiguration : IEntityTypeConfiguration<ManufacturingOrder>
{
    public void Configure(EntityTypeBuilder<ManufacturingOrder> builder)
    {
        builder.Ignore(x => x.Status);
        builder.HasOne(x => x.StatusDefinition).WithMany().HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.Notes).HasMaxLength(500);
        builder.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.DestinationVault).WithMany().HasForeignKey(x => x.DestinationVaultId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(x => x.Materials).WithOne(x => x.ManufacturingOrder).HasForeignKey(x => x.ManufacturingOrderId);
    }
}

internal sealed class ManufacturingStatusDefinitionConfiguration : IEntityTypeConfiguration<ManufacturingStatusDefinition>
{
    public void Configure(EntityTypeBuilder<ManufacturingStatusDefinition> builder)
    {
        builder.ToTable("ManufacturingStatus");
        builder.Property(x => x.Code).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.HasAlternateKey(x => x.Code);
        builder.HasData(
            new { Id = 1, Code = "Pending", Name = "Pendiente", SortOrder = 1, IsActive = true },
            new { Id = 2, Code = "Confirmed", Name = "Confirmada", SortOrder = 2, IsActive = true },
            new { Id = 3, Code = "Cancelled", Name = "Cancelada", SortOrder = 3, IsActive = true });
    }
}
