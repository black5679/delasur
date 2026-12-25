using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Payments;
using DeLaSur.Application.Store;
using DeLaSur.Application.Sales.StoreCheckout;
using DeLaSur.Application.Sales.Register;
using DeLaSur.Domain.Billing;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Pricing;
using DeLaSur.Domain.Users;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class StoreCheckoutTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Checkout_uses_database_prices_and_persists_attempt_before_calling_gateway()
    {
        await using ApplicationDbContext context = database.CreateContext();
        (int userId, int stockId) = await Seed(context);
        var gateway = new Gateway(context);
        var handler = new CreateCheckoutCommandHandler(context, new Customer(userId), gateway);

        Result<PaymentSession> result = await handler.Handle(CreateRequest(stockId, 2), default);

        Assert.True(result.IsSuccess);
        Assert.NotNull(gateway.Request);
        Assert.Equal(236m, gateway.Request.Amount);
        Assert.Equal("PEN", gateway.Request.Currency);
        Assert.Equal(userId, gateway.Request.CustomerId);
        Assert.True(gateway.AttemptExisted);
        Assert.Equal(5, (await context.ItemStocks.SingleAsync()).Stock);
        Assert.True((await new GetCheckoutStatusQueryHandler(context, new Customer(userId + 1))
            .Handle(new(gateway.Request.TransactionId), default)).IsFailure);
    }

    [Fact]
    public async Task Insufficient_stock_does_not_create_attempt_or_call_gateway()
    {
        await using ApplicationDbContext context = database.CreateContext();
        (int userId, int stockId) = await Seed(context);
        var gateway = new Gateway(context);
        Result<PaymentSession> result = await new CreateCheckoutCommandHandler(context, new Customer(userId), gateway)
            .Handle(CreateRequest(stockId, 6), default);

        Assert.Equal("Store.CartChanged", result.Error.Code);
        Assert.Null(gateway.Request);
        Assert.Empty(await context.SalePaymentAttempts.ToListAsync());
    }

    [Theory]
    [InlineData(true, 2, true)]
    [InlineData(true, 6, false)]
    [InlineData(false, 2, false)]
    public async Task Bypass_registers_only_when_enabled_and_stock_is_available(bool bypass, int quantity, bool succeeds)
    {
        await using ApplicationDbContext context = database.CreateContext();
        (int userId, int stockId) = await Seed(context);
        var gateway = new Gateway(context) { Enabled = false };
        var customer = new Customer(userId);
        var handler = new SubmitStoreCheckoutCommandHandler(new Settings(bypass),
            new CreateCheckoutCommandHandler(context, customer, gateway),
            new StoreCheckoutCommandHandler(context, customer, new RegisterSaleCommandHandler(context, new Clock())));

        Result<StoreCheckoutResponse> result = await handler.Handle(new(CreateRequest(stockId, quantity)), default);

        Assert.Equal(succeeds, result.IsSuccess);
        Assert.Null(gateway.Request);
        Assert.Empty(await context.SalePaymentAttempts.ToListAsync());
        Assert.Equal(succeeds ? 3 : 5, (await context.ItemStocks.SingleAsync()).Stock);
        Assert.Equal(succeeds ? 1 : 0, await context.Sales.CountAsync());
        if (succeeds)
        {
            Assert.Null(result.Value.Payment);
            Assert.Equal(236m, result.Value.Sale!.Total);
            Assert.Equal(ElectronicInvoiceStatusCode.Pending, result.Value.Sale.InvoiceStatus);
            Assert.Null((await context.Sales.SingleAsync()).PaymentReference);
        }
    }

    private sealed class Settings(bool bypass) : IStoreCheckoutSettings
    {
        public bool BypassPaymentGateway => bypass;
    }

    private sealed class Clock : IDateTimeProvider
    {
        public DateTime UtcNow => new(2026, 11, 8, 0, 0, 0, DateTimeKind.Utc);
    }

    private static CreateCheckoutCommand CreateRequest(int stockId, int quantity) =>
        new(2, "76543210", "999999999", "Av. Principal 123", "Lima", "Lima", "15001", [new(stockId, quantity)]);

    private static async Task<(int UserId, int StockId)> Seed(ApplicationDbContext context)
    {
        var customer = new User("CUSTOMER@EXAMPLE.TEST", "Test", "Customer", "password", UserRole.Customer);
        var item = new Item("Amethyst", "Gem");
        var vaultType = new VaultType("MAIN", "Main vault");
        context.AddRange(customer, item, vaultType);
        await context.SaveChangesAsync();
        var vault = new Vault(vaultType.Id, "Main vault");
        context.Vaults.Add(vault);
        await context.SaveChangesAsync();
        var stock = new ItemStock(item.Id, vault.Id, "Amethyst", 10, 8, 5, 1.75m, 5);
        context.ItemStocks.Add(stock);
        await context.SaveChangesAsync();
        context.ItemStockPrices.Add(new ItemStockPrice(stock.Id, 118m, "PEN"));
        await context.SaveChangesAsync();
        return (customer.Id, stock.Id);
    }

    private sealed class Customer(int userId) : IUserContext
    {
        public bool IsAuthenticated => true;
        public int UserId => userId;
    }

    private sealed class Gateway(ApplicationDbContext context) : IStorePaymentGateway
    {
        public bool Enabled { get; init; } = true;
        public bool IsConfigured => true;
        public PaymentSessionRequest? Request { get; private set; }
        public bool AttemptExisted { get; private set; }
        public async Task<Result<PaymentSession>> CreateSessionAsync(PaymentSessionRequest request, CancellationToken cancellationToken)
        {
            Request = request;
            AttemptExisted = await context.SalePaymentAttempts.AnyAsync(x => x.TransactionId == request.TransactionId, cancellationToken);
            return new PaymentSession("token", "public-key", new Uri("https://example.test/sdk"), new { transactionId = request.TransactionId });
        }
        public bool IsValidSignature(string payload, string signature) => false;
        public Result<PaymentReceipt> ReadReceipt(string payload) => throw new NotSupportedException();
    }
}
