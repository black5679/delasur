using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Users.Login;
using DeLaSur.Domain.Users;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
    Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class RefreshSessionCommandHandlerTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Valid_refresh_token_is_rotated()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var user = new User("refresh@delasur.local", "Refresh", "User", "hash", UserRole.Operator);
        user.SetRefreshToken("hash:old-token", DateTime.UtcNow.AddHours(1));
        context.Users.Add(user);
        await context.SaveChangesAsync();
        var tokenProvider = new TestTokenProvider();

        Result<AuthenticationResult> result = await new RefreshSessionCommandHandler(context, tokenProvider)
            .Handle(new RefreshSessionCommand("old-token"), default);

        context.ChangeTracker.Clear();
        User storedUser = await context.Users.SingleAsync(candidate => candidate.Id == user.Id);
        Assert.True(result.IsSuccess);
        Assert.Equal("access-token", result.Value.AccessToken);
        Assert.Equal("new-refresh-token", result.Value.RefreshToken);
        Assert.Equal("hash:new-refresh-token", storedUser.RefreshTokenHash);
    }

    [Fact]
    public async Task Unknown_refresh_token_is_rejected()
    {
        await using ApplicationDbContext context = database.CreateContext();

        Result<AuthenticationResult> result = await new RefreshSessionCommandHandler(context, new TestTokenProvider())
            .Handle(new RefreshSessionCommand("unknown"), default);

        Assert.True(result.IsFailure);
        Assert.Equal(UserErrors.InvalidRefreshToken, result.Error);
    }

    [Fact]
    public async Task Expired_refresh_token_is_rejected()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var user = new User("expired@delasur.local", "Expired", "User", "hash", UserRole.Operator);
        user.SetRefreshToken("hash:expired-token", DateTime.UtcNow.AddMinutes(-1));
        context.Users.Add(user);
        await context.SaveChangesAsync();

        Result<AuthenticationResult> result = await new RefreshSessionCommandHandler(context, new TestTokenProvider())
            .Handle(new RefreshSessionCommand("expired-token"), default);

        Assert.True(result.IsFailure);
        Assert.Equal(UserErrors.InvalidRefreshToken, result.Error);
    }

    [Fact]
    public async Task Revoke_clears_the_stored_refresh_token()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var user = new User("revoke@delasur.local", "Revoke", "User", "hash", UserRole.Operator);
        user.SetRefreshToken("hash:token-to-revoke", DateTime.UtcNow.AddHours(1));
        context.Users.Add(user);
        await context.SaveChangesAsync();

        Result result = await new RevokeSessionCommandHandler(context, new TestTokenProvider())
            .Handle(new RevokeSessionCommand("token-to-revoke"), default);

        context.ChangeTracker.Clear();
        User storedUser = await context.Users.SingleAsync(candidate => candidate.Id == user.Id);
        Assert.True(result.IsSuccess);
        Assert.Null(storedUser.RefreshTokenHash);
        Assert.Null(storedUser.RefreshTokenExpiresAt);
    }

    private sealed class TestTokenProvider : ITokenProvider
    {
        public string Create(User user) => "access-token";
        public string CreateRefreshToken() => "new-refresh-token";
        public string HashRefreshToken(string refreshToken) => $"hash:{refreshToken}";
        public DateTime GetRefreshTokenExpiration() => DateTime.UtcNow.AddDays(7);
    }
}
