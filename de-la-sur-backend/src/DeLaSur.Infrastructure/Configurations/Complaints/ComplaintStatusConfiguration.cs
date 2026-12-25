using DeLaSur.Domain.Complaints;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Complaints;

internal sealed class ComplaintStatusConfiguration : IEntityTypeConfiguration<ComplaintStatus>
{
    public void Configure(EntityTypeBuilder<ComplaintStatus> builder)
    {
        builder.Property(x => x.Code).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.HasAlternateKey(x => x.Code);
        builder.HasData(
            new { Id = 1, Code = "Pending", Name = "Pendiente", SortOrder = 1, IsFinal = false, IsActive = true },
            new { Id = 2, Code = "Answered", Name = "Respondido", SortOrder = 2, IsFinal = true, IsActive = true });
    }
}
