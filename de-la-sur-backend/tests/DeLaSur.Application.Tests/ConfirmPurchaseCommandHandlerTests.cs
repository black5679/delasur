using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Purchasing.Confirm;
using DeLaSur.Domain.Purchasing;
using DeLaSur.Domain.Suppliers;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
    Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class ConfirmPurchaseCommandHandlerTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Confirms_pending_purchase()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Purchase purchase = await CreatePurchase(context, "Pending");

        Result result = await new ConfirmPurchaseCommandHandler(context).Handle(new(purchase.Id), default);

        context.ChangeTracker.Clear();
        Assert.True(result.IsSuccess);
        Assert.Equal("Confirmed", (await context.Purchases.SingleAsync(x => x.Id == purchase.Id)).Status);
    }

    [Theory]
    [InlineData("Confirmed")]
    [InlineData("Received")]
    [InlineData("Cancelled")]
    public async Task Rejects_purchase_that_is_not_pending(string status)
    {
        await using ApplicationDbContext context = database.CreateContext();
        Purchase purchase = await CreatePurchase(context, status);

        Result result = await new ConfirmPurchaseCommandHandler(context).Handle(new(purchase.Id), default);

        Assert.True(result.IsFailure);
        Assert.Equal("Purchasing.CannotConfirm", result.Error.Code);
    }

    private static async Task<Purchase> CreatePurchase(ApplicationDbContext context, string status)
    {
        var supplier = new Supplier($"Proveedor {status}", "RUC", $"20{Guid.NewGuid():N}"[..11], null, null, null, null, null);
        context.Suppliers.Add(supplier);
        await context.SaveChangesAsync();
        var purchase = new Purchase(supplier.Id, DateTime.UtcNow, "Factura", $"F-{Guid.NewGuid():N}",
            "PEN", 1, "Cash", null, null, status, null, 0, 0, 0);
        context.Purchases.Add(purchase);
        await context.SaveChangesAsync();
        return purchase;
    }
}
