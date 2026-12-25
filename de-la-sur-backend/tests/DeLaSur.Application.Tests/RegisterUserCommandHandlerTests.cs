using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Users.Register;
using DeLaSur.Domain.Users;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.CodeAnalysis;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class RegisterUserCommandHandlerTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task First_user_is_registered_as_admin()
    {
        await using ApplicationDbContext context = database.CreateContext();
        RegisterUserCommandHandler handler = new(context, new TestPasswordHasher(), new TestUserContext());

        await handler.Handle(new RegisterUserCommand("first@delasur.local", "First", "User", "password123"), default);

        User user = await context.Users.SingleAsync();
        Assert.True(user.HasRole(UserRole.Admin));
    }

    [Fact]
    public async Task Unauthenticated_request_cannot_register_a_second_user()
    {
        await using ApplicationDbContext context = database.CreateContext();
        context.Users.Add(new User("admin@delasur.local", "Admin", "User", "hash", UserRole.Admin));
        await context.SaveChangesAsync();
        RegisterUserCommandHandler handler = new(context, new TestPasswordHasher(), new TestUserContext());

        Result result = await handler.Handle(new RegisterUserCommand("second@delasur.local", "Second", "User", "password123"), default);

        Assert.True(result.IsFailure);
        Assert.Equal(UserErrors.RegistrationRequiresAdmin, result.Error);
    }

    [Fact]
    public async Task Admin_registers_following_users_as_operators()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var admin = new User("admin@delasur.local", "Admin", "User", "hash", UserRole.Admin);
        context.Users.Add(admin);
        await context.SaveChangesAsync();
        RegisterUserCommandHandler handler = new(context, new TestPasswordHasher(), new TestUserContext(true, admin.Id));

        await handler.Handle(new RegisterUserCommand("operator@delasur.local", "Operator", "User", "password123"), default);

        User user = await context.Users.SingleAsync(user => user.Email == "operator@delasur.local");
        Assert.True(user.HasRole(UserRole.Operator));
    }

    private sealed class TestPasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => password;
        public bool Verify(string password, string passwordHash) => password == passwordHash;
    }

    private sealed class TestUserContext(bool isAuthenticated = false, int userId = 0) : IUserContext
    {
        public bool IsAuthenticated => isAuthenticated;
        public int UserId => userId;
    }
}
