using DeLaSur.Domain.Complaints;
using DeLaSur.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Xunit;
using System.Diagnostics.CodeAnalysis;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class ReferenceDataIntegrityTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Reference_tables_should_contain_required_transactional_codes()
    {
        await using ApplicationDbContext context = database.CreateContext();

        Assert.True(await context.IdentityDocumentTypes.AnyAsync(x => x.Code == "DNI"));
        Assert.True(await context.VoucherTypes.AnyAsync(x => x.Code == "Factura"));
        Assert.True(await context.Currencies.AnyAsync(x => x.Code == "PEN"));
        Assert.True(await context.PaymentTerms.AnyAsync(x => x.Code == "Cash"));
        Assert.True(await context.ComplaintStatuses.AnyAsync(x => x.Code == "Pending"));
    }

    [Fact]
    public async Task Complaint_should_reject_an_unknown_document_type()
    {
        await using ApplicationDbContext context = database.CreateContext();
        context.Complaints.Add(new Complaint("Ana Pérez", "UNKNOWN", "12345678", "Lima", "999999999",
            "ana@example.com", false, null, null, null, null, "Product", "Anillo", null, "Claim",
            "El producto llegó dañado", "Solicito el cambio"));

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }
}
