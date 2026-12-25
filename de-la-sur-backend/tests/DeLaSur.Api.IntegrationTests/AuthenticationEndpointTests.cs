using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Globalization;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Domain.Users;
using DeLaSur.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace DeLaSur.Api.IntegrationTests;

public sealed class AuthenticationEndpointTests(ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    [Fact]
    public async Task Login_returns_access_token_and_secure_refresh_cookie()
    {
        string email = UniqueEmail("login");
        await factory.CreateUserAsync(email, "correct-password");
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.PostAsJsonAsync(
            "/api/users/login", new { email, password = "correct-password" });

        string cookie = GetRefreshCookie(response);
        string accessToken = await GetAccessToken(response);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotEmpty(accessToken);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("path=/api/users", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("expires=", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Login_with_remember_me_returns_persistent_refresh_cookie()
    {
        string email = UniqueEmail("remember-login");
        await factory.CreateUserAsync(email, "correct-password");
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.PostAsJsonAsync(
            "/api/users/login", new { email, password = "correct-password", rememberMe = true });

        string refreshCookie = GetRefreshCookie(response);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("expires=", refreshCookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains(response.Headers.GetValues("Set-Cookie"), cookie =>
            cookie.StartsWith("de_la_sur_remember=1", StringComparison.Ordinal) &&
            cookie.Contains("expires=", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Login_rejects_invalid_password_without_refresh_cookie()
    {
        string email = UniqueEmail("invalid-password");
        await factory.CreateUserAsync(email, "correct-password");
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.PostAsJsonAsync(
            "/api/users/login", new { email, password = "wrong-password" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.False(response.Headers.TryGetValues("Set-Cookie", out _));
    }

    [Fact]
    public async Task Login_rejects_inactive_user()
    {
        string email = UniqueEmail("inactive");
        await factory.CreateUserAsync(email, "correct-password", isActive: false);
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.PostAsJsonAsync(
            "/api/users/login", new { email, password = "correct-password" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_rotates_cookie_and_returns_new_access_token()
    {
        string email = UniqueEmail("refresh-http");
        await factory.CreateUserAsync(email, "password");
        using HttpClient client = factory.CreateClient();
        HttpResponseMessage login = await client.PostAsJsonAsync(
            "/api/users/login", new { email, password = "password" });
        string originalRefreshToken = GetCookieValue(GetRefreshCookie(login));

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/users/refresh");
        request.Headers.Add("Cookie", $"de_la_sur_refresh={originalRefreshToken}");
        HttpResponseMessage refresh = await client.SendAsync(request);

        string rotatedRefreshToken = GetCookieValue(GetRefreshCookie(refresh));
        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
        Assert.NotEmpty(await GetAccessToken(refresh));
        Assert.NotEqual(originalRefreshToken, rotatedRefreshToken);
    }

    [Fact]
    public async Task Refresh_preserves_remember_me_cookie_persistence()
    {
        string email = UniqueEmail("remember-refresh");
        await factory.CreateUserAsync(email, "password");
        using HttpClient client = factory.CreateClient();
        HttpResponseMessage login = await client.PostAsJsonAsync(
            "/api/users/login", new { email, password = "password", rememberMe = true });
        string originalRefreshToken = GetCookieValue(GetRefreshCookie(login));

        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/users/refresh");
        request.Headers.Add("Cookie",
            $"de_la_sur_refresh={originalRefreshToken}; de_la_sur_remember=1");
        HttpResponseMessage refresh = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
        Assert.Contains("expires=", GetRefreshCookie(refresh), StringComparison.OrdinalIgnoreCase);
        Assert.Contains(refresh.Headers.GetValues("Set-Cookie"), cookie =>
            cookie.StartsWith("de_la_sur_remember=1", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Refresh_without_cookie_is_unauthorized()
    {
        using HttpClient client = factory.CreateClient();

        HttpResponseMessage response = await client.PostAsync("/api/users/refresh", null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Expired_refresh_cookie_is_rejected_and_deleted()
    {
        string email = UniqueEmail("expired-refresh");
        User user = await factory.CreateUserAsync(email, "password");
        const string expiredToken = "expired-refresh-token";
        await SetRefreshTokenAsync(user.Id, expiredToken, DateTime.UtcNow.AddMinutes(-1));
        using HttpClient client = factory.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/users/refresh");
        request.Headers.Add("Cookie", $"de_la_sur_refresh={expiredToken}");

        HttpResponseMessage response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        string deletionCookie = GetRefreshCookie(response);
        Assert.Contains("de_la_sur_refresh=", deletionCookie, StringComparison.Ordinal);
        Assert.Contains("expires=", deletionCookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Logout_revokes_refresh_token_and_deletes_cookie()
    {
        string email = UniqueEmail("logout");
        User user = await factory.CreateUserAsync(email, "password");
        using HttpClient client = factory.CreateClient();
        HttpResponseMessage login = await client.PostAsJsonAsync(
            "/api/users/login", new { email, password = "password" });
        string refreshToken = GetCookieValue(GetRefreshCookie(login));
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/users/logout");
        request.Headers.Add("Cookie", $"de_la_sur_refresh={refreshToken}");

        HttpResponseMessage logout = await client.SendAsync(request);

        using IServiceScope scope = factory.Services.CreateScope();
        User storedUser = await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>()
            .Users.SingleAsync(candidate => candidate.Id == user.Id);
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Null(storedUser.RefreshTokenHash);
        Assert.Null(storedUser.RefreshTokenExpiresAt);
        Assert.Contains("expires=", GetRefreshCookie(logout),
            StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Valid_access_token_allows_current_user_request()
    {
        string email = UniqueEmail("valid-access");
        await factory.CreateUserAsync(email, "password");
        using HttpClient client = factory.CreateClient();
        HttpResponseMessage login = await client.PostAsJsonAsync(
            "/api/users/login", new { email, password = "password" });
        string accessToken = await GetAccessToken(login);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        HttpResponseMessage response = await client.GetAsync("/api/users/me");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Expired_access_token_is_unauthorized()
    {
        string email = UniqueEmail("expired-access");
        User user = await factory.CreateUserAsync(email, "password");
        string accessToken = CreateExpiredAccessToken(user);
        using HttpClient client = factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        HttpResponseMessage response = await client.GetAsync("/api/users/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task SetRefreshTokenAsync(int userId, string refreshToken, DateTime expiresAt)
    {
        using IServiceScope scope = factory.Services.CreateScope();
        ApplicationDbContext context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        ITokenProvider tokenProvider = scope.ServiceProvider.GetRequiredService<ITokenProvider>();
        User user = await context.Users.SingleAsync(candidate => candidate.Id == userId);
        user.SetRefreshToken(tokenProvider.HashRefreshToken(refreshToken), expiresAt);
        await context.SaveChangesAsync();
    }

    private static string CreateExpiredAccessToken(User user)
    {
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(ApiWebApplicationFactory.JwtSecret)),
            SecurityAlgorithms.HmacSha256);
        var descriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString(CultureInfo.InvariantCulture))
            ]),
            NotBefore = DateTime.UtcNow.AddMinutes(-10),
            Expires = DateTime.UtcNow.AddMinutes(-5),
            SigningCredentials = credentials,
            Issuer = ApiWebApplicationFactory.JwtIssuer,
            Audience = ApiWebApplicationFactory.JwtAudience
        };
        return new JsonWebTokenHandler().CreateToken(descriptor);
    }

    private static async Task<string> GetAccessToken(HttpResponseMessage response)
    {
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return json.RootElement.GetProperty("accessToken").GetString()!;
    }

    private static string GetRefreshCookie(HttpResponseMessage response) =>
        Assert.Single(response.Headers.GetValues("Set-Cookie"), cookie =>
            cookie.StartsWith("de_la_sur_refresh=", StringComparison.Ordinal));

    private static string GetCookieValue(string setCookie)
    {
        string pair = setCookie.Split(';', 2)[0];
        return Uri.UnescapeDataString(pair[(pair.IndexOf('=', StringComparison.Ordinal) + 1)..]);
    }

    private static string UniqueEmail(string prefix) =>
        $"{prefix}-{Guid.NewGuid():N}@delasur.local";
}
