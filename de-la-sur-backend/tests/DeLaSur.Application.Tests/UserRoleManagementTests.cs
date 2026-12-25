using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Users.Get;
using DeLaSur.Application.Users.Manage;
using DeLaSur.Domain.Users;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class UserRoleManagementTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task User_list_returns_all_assigned_roles()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var user = new User("MULTIROLE@DELASUR.LOCAL", "Multi", "Role", "password", UserRole.Operator);
        user.AddRole(UserRole.Customer);
        context.Users.Add(user);
        await context.SaveChangesAsync();
        var handler = new GetUsersQueryHandler(context);

        Result<IEnumerable<GetUsersResponse>> result = await handler.Handle(new GetUsersQuery(), default);

        GetUsersResponse response = Assert.Single(result.Value, value => value.Email == user.Email);
        Assert.Contains(nameof(UserRole.Operator), response.Roles);
        Assert.Contains(nameof(UserRole.Customer), response.Roles);
    }

    [Fact]
    public async Task User_roles_can_be_replaced_with_multiple_assignments()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var user = new User("OPERATOR@DELASUR.LOCAL", "Operator", "User", "password", UserRole.Operator);
        context.Users.Add(user);
        await context.SaveChangesAsync();
        var handler = new UpdateUserCommandHandler(context, new TestPasswordHasher(), new TestUserContext());
        var command = new UpdateUserCommand(user.Id, user.Email, user.FirstName, user.LastName, null, ["Operator", "Customer"], true);

        await handler.Handle(command, default);

        User updatedUser = await context.Users.Include(value => value.Roles).SingleAsync(value => value.Id == user.Id);
        Assert.True(updatedUser.HasRole(UserRole.Operator));
        Assert.True(updatedUser.HasRole(UserRole.Customer));
    }

    private sealed class TestPasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => password;
        public bool Verify(string password, string passwordHash) => password == passwordHash;
    }

    private sealed class TestUserContext : IUserContext
    {
        public bool IsAuthenticated => true;
        public int UserId => 999;
    }
}