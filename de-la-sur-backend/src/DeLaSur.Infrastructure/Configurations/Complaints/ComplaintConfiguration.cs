using DeLaSur.Domain.Complaints;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Complaints;

internal sealed class ComplaintConfiguration : AuditableEntityConfiguration<Complaint>
{
    public override void Configure(EntityTypeBuilder<Complaint> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.Code).HasMaxLength(30);
        builder.HasIndex(x => x.Code).IsUnique().HasFilter("[Code] IS NOT NULL");
        builder.Property(x => x.ConsumerName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.DocumentType).HasMaxLength(30).IsRequired();
        builder.Property(x => x.DocumentNumber).HasMaxLength(20).IsRequired();
        builder.HasOne(x => x.IdentityDocumentType).WithMany().HasForeignKey(x => x.DocumentType)
            .HasPrincipalKey(x => x.Code).OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.Address).HasMaxLength(300).IsRequired();
        builder.Property(x => x.Phone).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(254).IsRequired();
        builder.Property(x => x.RepresentativeName).HasMaxLength(200);
        builder.Property(x => x.RepresentativeAddress).HasMaxLength(300);
        builder.Property(x => x.RepresentativePhone).HasMaxLength(30);
        builder.Property(x => x.RepresentativeEmail).HasMaxLength(254);
        builder.Property(x => x.GoodType).HasMaxLength(20).IsRequired();
        builder.Property(x => x.GoodType).HasConversion<string>();
        builder.Property(x => x.GoodDescription).HasMaxLength(500).IsRequired();
        builder.Property(x => x.ClaimedAmount).HasPrecision(18, 2);
        builder.Property(x => x.Type).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Type).HasConversion<string>();
        builder.Property(x => x.Detail).HasMaxLength(2000).IsRequired();
        builder.Property(x => x.Request).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.Status).HasMaxLength(20).IsRequired();
        builder.HasOne(x => x.ComplaintStatus).WithMany().HasForeignKey(x => x.Status)
            .HasPrincipalKey(x => x.Code).OnDelete(DeleteBehavior.Restrict);
        builder.Property(x => x.ProviderResponse).HasMaxLength(4000);
    }
}
