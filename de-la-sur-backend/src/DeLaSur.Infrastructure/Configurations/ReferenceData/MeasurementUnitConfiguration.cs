using DeLaSur.Domain.ReferenceData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.ReferenceData;

internal sealed class MeasurementUnitConfiguration : ReferenceTypeConfiguration<MeasurementUnit>
{
    public override void Configure(EntityTypeBuilder<MeasurementUnit> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.Symbol).HasMaxLength(10).IsRequired();
        builder.HasData(new { Id = 1, Code = "MM", Name = "Milímetro", Symbol = "mm", SortOrder = 1, IsActive = true },
            new { Id = 2, Code = "CM", Name = "Centímetro", Symbol = "cm", SortOrder = 2, IsActive = true });
    }
}
