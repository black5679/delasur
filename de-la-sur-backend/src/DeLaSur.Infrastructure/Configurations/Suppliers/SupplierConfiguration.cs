using DeLaSur.Domain.Suppliers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Suppliers;

internal sealed class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.Property(x => x.Name).HasMaxLength(150).IsRequired();
        builder.Property(x => x.DocumentType).HasMaxLength(30).IsRequired();
        builder.Property(x => x.DocumentNumber).HasMaxLength(20).IsRequired();
        builder.Property(x => x.ContactName).HasMaxLength(150);
        builder.Property(x => x.Email).HasMaxLength(254);
        builder.Property(x => x.Phone).HasMaxLength(30);
        builder.Property(x => x.Address).HasMaxLength(300);
        builder.Property(x => x.Notes).HasMaxLength(500);
        builder.HasIndex(x => new { x.DocumentType, x.DocumentNumber }).IsUnique();
        builder.HasOne(x => x.IdentityDocumentType).WithMany().HasForeignKey(x => x.DocumentType)
            .HasPrincipalKey(x => x.Code).OnDelete(DeleteBehavior.Restrict);
    }
}
