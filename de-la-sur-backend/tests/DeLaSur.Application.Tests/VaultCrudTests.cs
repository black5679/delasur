using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Vaults;
using DeLaSur.Domain.Catalog;
using DeLaSur.Domain.Inventory;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class VaultCrudTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Create_and_update_vault_should_persist_data()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var type = new VaultType("RAW", "Raw materials");
        context.VaultTypes.Add(type);
        await context.SaveChangesAsync();
        Result<int> created = await new CreateVaultCommandHandler(context).Handle(new(type.Id, "Main vault"), default);
        Result updated = await new UpdateVaultCommandHandler(context).Handle(new(created.Value, type.Id, "Secondary vault", false), default);
        Vault vault = await context.Vaults.SingleAsync();
        Assert.True(created.IsSuccess);
        Assert.True(updated.IsSuccess);
        Assert.Equal("Secondary vault", vault.Name);
        Assert.False(vault.IsActive);
    }

    [Fact]
    public async Task Duplicate_name_should_be_rejected()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var type = new VaultType("RAW", "Raw materials");
        context.VaultTypes.Add(type);
        await context.SaveChangesAsync();
        context.Vaults.Add(new Vault(type.Id, "Main vault"));
        await context.SaveChangesAsync();
        Result<int> result = await new CreateVaultCommandHandler(context).Handle(new(type.Id, "Main vault"), default);
        Assert.True(result.IsFailure);
        Assert.Equal("Vaults.DuplicateName", result.Error.Code);
    }

    [Fact]
    public async Task Delete_vault_with_stock_should_deactivate_and_preserve_it()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var type = new VaultType("RAW", "Raw materials");
        var item = new Item("Gem", null);
        context.VaultTypes.Add(type);
        context.Items.Add(item);
        await context.SaveChangesAsync();
        var vault = new Vault(type.Id, "Main vault");
        context.Vaults.Add(vault);
        await context.SaveChangesAsync();
        context.ItemStocks.Add(new ItemStock(item.Id, vault.Id, "Gem", 1, 1, 1, 1, 1));
        await context.SaveChangesAsync();
        Result result = await new DeactivateVaultCommandHandler(context).Handle(new(vault.Id), default);
        context.ChangeTracker.Clear();
        Vault persisted = await context.Vaults.SingleAsync(x => x.Id == vault.Id);
        Assert.True(result.IsSuccess);
        Assert.False(persisted.IsActive);
    }
}
