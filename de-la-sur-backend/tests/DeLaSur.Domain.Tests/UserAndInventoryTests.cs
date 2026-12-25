using DeLaSur.Domain.Inventory;
using DeLaSur.Domain.Users;
using Xunit;

namespace DeLaSur.Domain.Tests;

public sealed class UserAndInventoryTests
{
    [Fact]
    public void User_should_keep_the_assigned_role()
    {
        var user = new User("admin@delasur.local", "Admin", "DeLaSur", "hash", UserRole.Admin);

        Assert.True(user.HasRole(UserRole.Admin));
    }

    [Fact]
    public void Item_stock_should_increment_existing_stock()
    {
        var itemStock = new ItemStock(1, 1, "Gem", 1, 1, 1, 1, 4);

        itemStock.Update(3);

        Assert.Equal(7, itemStock.Stock);
    }
}
