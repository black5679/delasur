using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Encodings.Web;
using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Email;
using DeLaSur.Domain.Users;
using DeLaSur.Infrastructure.Database;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Primitives;
using Xunit;

namespace DeLaSur.Api.IntegrationTests;

public sealed class ApiWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string AuthenticationScheme = "IntegrationTests";
    public const string JwtSecret = "integration-tests-secret-key-with-at-least-32-characters";
    public const string JwtIssuer = "DeLaSur.IntegrationTests";
    public const string JwtAudience = "DeLaSur.IntegrationTests.Client";
    private const string TestOrBearerScheme = "TestOrBearer";
    private readonly SqliteConnection connection = new("Data Source=:memory:");
    private readonly ServiceProvider sqliteServices = new ServiceCollection()
        .AddEntityFrameworkSqlite()
        .BuildServiceProvider();
    public RecordingEmailSender EmailSender { get; } = new();

    public async Task InitializeAsync()
    {
        await connection.OpenAsync();
        using IServiceScope scope = Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.EnsureCreatedAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await DisposeAsync();
        await connection.DisposeAsync();
        await sqliteServices.DisposeAsync();
    }

    public HttpClient CreateAuthenticatedClient()
    {
        HttpClient client = CreateClient();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(AuthenticationScheme);
        return client;
    }

    public async Task<User> CreateUserAsync(
        string email, string password, UserRole role = UserRole.Operator, bool isActive = true)
    {
        using IServiceScope scope = Services.CreateScope();
        ApplicationDbContext context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        IPasswordHasher passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var user = new User(email, "Integration", "User", passwordHasher.Hash(password), role);
        if (!isActive)
        {
            user.Update(user.Email, user.FirstName, user.LastName, false, null);
        }
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return user;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Secret"] = JwtSecret,
                ["Jwt:Issuer"] = JwtIssuer,
                ["Jwt:Audience"] = JwtAudience,
                ["Jwt:ExpirationInMinutes"] = "5",
                ["Jwt:RefreshExpirationInDays"] = "7",
                ["Izipay:Enabled"] = "false",
                ["StoreCheckout:BypassPaymentGateway"] = "false",
                ["Izipay:HashKey"] = "integration-izipay-hash-key",
                ["Storage:S3:BucketName"] = "integration-tests",
                ["Storage:S3:Region"] = "us-east-1",
                ["Storage:S3:ServiceUrl"] = "http://localhost:9000",
                ["Storage:S3:AccessKey"] = "integration-tests",
                ["Storage:S3:SecretKey"] = "integration-tests",
                ["Storage:S3:ForcePathStyle"] = "true",
                ["ConnectionStrings:Database"] = "Server=(local);Database=IntegrationTests"
            }));
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
            services.RemoveAll<ApplicationDbContext>();
            services.RemoveAll<IApplicationDbContext>();
            services.RemoveAll<IEmailSender>();
            services.RemoveAll<IHostedService>();

            services.AddDbContext<ApplicationDbContext>((serviceProvider, options) => options
                .UseSqlite(connection)
                .UseInternalServiceProvider(sqliteServices)
                .AddInterceptors(serviceProvider.GetServices<ISaveChangesInterceptor>()));
            services.AddScoped<IApplicationDbContext>(provider =>
                provider.GetRequiredService<ApplicationDbContext>());
            services.AddSingleton<IEmailSender>(EmailSender);
        });
        builder.ConfigureTestServices(services =>
        {
            services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = TestOrBearerScheme;
                    options.DefaultChallengeScheme = TestOrBearerScheme;
                })
                .AddPolicyScheme(TestOrBearerScheme, TestOrBearerScheme, options =>
                {
                    options.ForwardDefaultSelector = context =>
                        context.Request.Headers.Authorization == AuthenticationScheme
                            ? AuthenticationScheme
                            : "Bearer";
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthenticationHandler>(
                    AuthenticationScheme, _ => { });
        });
    }

    public sealed record SentEmail(string Recipient, string Subject, string Html);

    public sealed class RecordingEmailSender : IEmailSender
    {
        private readonly List<SentEmail> messages = [];
        public IReadOnlyList<SentEmail> Messages => messages;

        public Task SendAsync(
            string recipient, string subject, string html, CancellationToken cancellationToken)
        {
            messages.Add(new SentEmail(recipient, subject, html));
            return Task.CompletedTask;
        }

        public void Clear() => messages.Clear();
    }

    private sealed class TestAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder)
        : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
    {
        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue("Authorization", out StringValues authorization) ||
                authorization != AuthenticationScheme)
            {
                return Task.FromResult(AuthenticateResult.NoResult());
            }

            Claim[] claims = [new(ClaimTypes.NameIdentifier, "999")];
            var identity = new ClaimsIdentity(claims, AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, AuthenticationScheme);
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }
}
