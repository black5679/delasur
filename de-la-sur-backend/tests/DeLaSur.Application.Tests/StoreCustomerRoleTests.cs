using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Users.Store;
using DeLaSur.Domain.Users;
using DeLaSur.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class StoreCustomerRoleTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Existing_backoffice_user_can_enable_store_access_with_the_same_password()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var user = new User("ADMIN@DELASUR.LOCAL", "Admin", "User", "valid-password", UserRole.Admin);
        context.Users.Add(user);
        await context.SaveChangesAsync();
        var handler = new RegisterStoreCustomerCommandHandler(context, new TestPasswordHasher());

        await handler.Handle(new RegisterStoreCustomerCommand(user.Email, user.FirstName, user.LastName, "valid-password"), default);

        User updatedUser = await context.Users.Include(value => value.Roles).SingleAsync(value => value.Email == user.Email);
        Assert.True(updatedUser.HasRole(UserRole.Admin));
        Assert.True(updatedUser.HasRole(UserRole.Customer));
    }

    [Fact]
    public async Task Existing_user_cannot_enable_store_access_with_an_invalid_password()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var user = new User("ADMIN@DELASUR.LOCAL", "Admin", "User", "valid-password", UserRole.Admin);
        context.Users.Add(user);
        await context.SaveChangesAsync();
        var handler = new RegisterStoreCustomerCommandHandler(context, new TestPasswordHasher());

        await handler.Handle(new RegisterStoreCustomerCommand(user.Email, user.FirstName, user.LastName, "invalid-password"), default);

        User unchangedUser = await context.Users.Include(value => value.Roles).SingleAsync(value => value.Email == user.Email);
        Assert.True(unchangedUser.HasRole(UserRole.Admin));
        Assert.False(unchangedUser.HasRole(UserRole.Customer));
    }

    private sealed class TestPasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => password;
        public bool Verify(string password, string passwordHash) => password == passwordHash;
    }
}