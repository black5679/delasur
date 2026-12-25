using DeLaSur.Domain.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Inventory;

internal sealed class VaultTypeConfiguration : IEntityTypeConfiguration<VaultType>
{
    public void Configure(EntityTypeBuilder<VaultType> builder)
    {
        builder.ToTable("VaultType");
    }
}
