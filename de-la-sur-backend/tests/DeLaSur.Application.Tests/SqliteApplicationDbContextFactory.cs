using DeLaSur.Infrastructure.Database;
using DeLaSur.Infrastructure.DomainEvents;
using DeLaSur.SharedKernel;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DeLaSur.Application.Tests;

internal sealed class SqliteApplicationDbContextFactory : IAsyncDisposable
{
    private readonly SqliteConnection connection = new("Data Source=:memory:");

    public async Task InitializeAsync()
    {
        await connection.OpenAsync();

        await using ApplicationDbContext context = CreateContext();
        await context.Database.EnsureCreatedAsync();
    }

    public ApplicationDbContext CreateContext(params IInterceptor[] interceptors)
    {
        DbContextOptionsBuilder<ApplicationDbContext> builder = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(connection);
        if (interceptors.Length > 0)
        {
            builder.AddInterceptors(interceptors);
        }

        return new ApplicationDbContext(builder.Options, new NullDomainEventsDispatcher());
    }

    public ValueTask DisposeAsync() => connection.DisposeAsync();

    private sealed class NullDomainEventsDispatcher : IDomainEventsDispatcher
    {
        public Task DispatchAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }
}
