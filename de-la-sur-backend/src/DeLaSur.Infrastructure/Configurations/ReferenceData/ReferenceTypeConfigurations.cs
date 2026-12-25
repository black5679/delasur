using DeLaSur.Domain.ReferenceData;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.ReferenceData;

internal abstract class ReferenceTypeConfiguration<T> : IEntityTypeConfiguration<T> where T : ReferenceType
{
    public virtual void Configure(EntityTypeBuilder<T> builder)
    {
        builder.Property(x => x.Code).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Name).HasMaxLength(100).IsRequired();
        builder.HasAlternateKey(x => x.Code);
    }
}

internal sealed class IdentityDocumentTypeConfiguration : ReferenceTypeConfiguration<IdentityDocumentType>
{
    public override void Configure(EntityTypeBuilder<IdentityDocumentType> builder)
    {
        base.Configure(builder);
        builder.HasData(
            new { Id = 1, Code = "DNI", Name = "Documento Nacional de Identidad", SortOrder = 1, IsActive = true },
            new { Id = 2, Code = "CE", Name = "Carné de Extranjería", SortOrder = 2, IsActive = true },
            new { Id = 3, Code = "PASAPORTE", Name = "Pasaporte", SortOrder = 3, IsActive = true },
            new { Id = 4, Code = "RUC", Name = "Registro Único de Contribuyentes", SortOrder = 4, IsActive = true },
            new { Id = 5, Code = "OTRO", Name = "Otro", SortOrder = 5, IsActive = true });
    }
}

internal sealed class VoucherTypeConfiguration : ReferenceTypeConfiguration<VoucherType>
{
    public override void Configure(EntityTypeBuilder<VoucherType> builder)
    {
        base.Configure(builder);
        builder.HasData(
            new { Id = 1, Code = "Factura", Name = "Factura", SortOrder = 1, IsActive = true },
            new { Id = 2, Code = "Boleta", Name = "Boleta de venta", SortOrder = 2, IsActive = true },
            new { Id = 3, Code = "Recibo", Name = "Recibo", SortOrder = 3, IsActive = true },
            new { Id = 4, Code = "NotaCredito", Name = "Nota de crédito", SortOrder = 4, IsActive = true },
            new { Id = 5, Code = "Otro", Name = "Otro comprobante", SortOrder = 5, IsActive = true });
    }
}

internal sealed class CurrencyConfiguration : ReferenceTypeConfiguration<Currency>
{
    public override void Configure(EntityTypeBuilder<Currency> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.Code).HasMaxLength(3);
        builder.HasData(
            new { Id = 1, Code = "PEN", Name = "Sol peruano", SortOrder = 1, IsActive = true },
            new { Id = 2, Code = "USD", Name = "Dólar estadounidense", SortOrder = 2, IsActive = true },
            new { Id = 3, Code = "EUR", Name = "Euro", SortOrder = 3, IsActive = true });
    }
}

internal sealed class PaymentTermConfiguration : ReferenceTypeConfiguration<PaymentTerm>
{
    public override void Configure(EntityTypeBuilder<PaymentTerm> builder)
    {
        base.Configure(builder);
        builder.HasData(
            new { Id = 1, Code = "Cash", Name = "Contado", SortOrder = 1, IsActive = true },
            new { Id = 2, Code = "Credit", Name = "Crédito", SortOrder = 2, IsActive = true });
    }
}
