using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Authorization;
using DeLaSur.Domain.Users;
using DeLaSur.Infrastructure.Authorization;
using DeLaSur.Infrastructure.Database;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
    Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class ComplaintPermissionTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Theory]
    [InlineData(UserRole.Admin)]
    [InlineData(UserRole.Operator)]
    public async Task Backoffice_roles_should_receive_complaint_management_permission(UserRole role)
    {
        await using ApplicationDbContext context = database.CreateContext();
        string email = role == UserRole.Admin ? "admin-permission@delasur.local" : "operator-permission@delasur.local";
        var user = new User(email, "Test", "User", "hash", role);
        context.Users.Add(user);
        await context.SaveChangesAsync();

        HashSet<string> permissions = await new PermissionProvider(context).GetForUserIdAsync(user.Id);

        Assert.Contains(PermissionCodes.ComplaintsManage, permissions);
    }

    [Fact]
    public async Task Customer_should_not_receive_complaint_management_permission()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var user = new User("customer@delasur.local", "Test", "Customer", "hash", UserRole.Customer);
        context.Users.Add(user);
        await context.SaveChangesAsync();

        HashSet<string> permissions = await new PermissionProvider(context).GetForUserIdAsync(user.Id);

        Assert.DoesNotContain(PermissionCodes.ComplaintsManage, permissions);
    }
}
