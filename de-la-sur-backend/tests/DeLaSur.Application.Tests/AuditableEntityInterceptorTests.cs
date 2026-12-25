using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Domain.Billing;
using DeLaSur.Infrastructure.Database;
using DeLaSur.Infrastructure.DomainEvents;
using DeLaSur.SharedKernel;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DeLaSur.Application.Tests;

public sealed class AuditableEntityInterceptorTests
{
    [Fact]
    public async Task Interceptor_sets_creation_and_update_audit_data()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        DateTime createdAt = new(2026, 7, 31, 12, 0, 0, DateTimeKind.Utc);
        var clock = new TestDateTimeProvider(createdAt);
        var userContext = new TestUserContext(true, 42);
        var interceptor = new AuditableEntityInterceptor(clock, userContext);
        DbContextOptions<ApplicationDbContext> options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection)
            .AddInterceptors(interceptor)
            .Options;
        await using var context = new ApplicationDbContext(options, new NullDomainEventsDispatcher());
        await context.Database.EnsureCreatedAsync();
        var invoice = new ElectronicInvoice(
            ElectronicInvoiceType.Receipt, "B001", 1, "12345678", "Cliente", 100, 18,
            ElectronicInvoiceStatusCode.Pending, "Pending", null);

        context.ElectronicInvoices.Add(invoice);
        await context.SaveChangesAsync();

        Assert.Equal(createdAt, invoice.CreatedAt);
        Assert.Equal(42, invoice.CreatedBy);
        Assert.True(invoice.IsActive);

        DateTime updatedAt = createdAt.AddMinutes(1);
        clock.UtcNow = updatedAt;
        invoice.MarkProcessing();
        await context.SaveChangesAsync();

        Assert.Equal(createdAt, invoice.CreatedAt);
        Assert.Equal(42, invoice.CreatedBy);
        Assert.Equal(updatedAt, invoice.UpdatedAt);
        Assert.Equal(42, invoice.UpdatedBy);
    }

    private sealed class TestDateTimeProvider(DateTime utcNow) : IDateTimeProvider
    {
        public DateTime UtcNow { get; set; } = utcNow;
    }

    private sealed class TestUserContext(bool isAuthenticated, int userId) : IUserContext
    {
        public bool IsAuthenticated => isAuthenticated;
        public int UserId => userId;
    }

    private sealed class NullDomainEventsDispatcher : IDomainEventsDispatcher
    {
        public Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }
}