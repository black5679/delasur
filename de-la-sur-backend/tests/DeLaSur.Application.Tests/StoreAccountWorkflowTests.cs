using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Email;
using DeLaSur.Application.Users.Store;
using DeLaSur.Domain.Users;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class StoreAccountWorkflowTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();
    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Registration_sends_verification_and_token_can_only_be_used_once()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var emails = new AccountEmails();
        var clock = new Clock();
        var register = new RegisterStoreAccountCommandHandler(
            new RegisterStoreCustomerCommandHandler(context, new PasswordHasher()), context, emails, clock);

        Result result = await register.Handle(new("customer@example.test", "Test", "Customer", "password"), default);

        User customer = await context.Users.SingleAsync();
        Assert.True(result.IsSuccess);
        Assert.Null(customer.EmailVerifiedAt);
        Assert.NotEqual(emails.Token, customer.AccountTokenHash);
        Assert.Equal(clock.UtcNow.AddHours(24), customer.AccountTokenExpiresAt);
        var verify = new VerifyStoreEmailCommandHandler(context, clock);
        Assert.True((await verify.Handle(new(emails.Token!), default)).IsSuccess);
        Assert.NotNull(customer.EmailVerifiedAt);
        Assert.True((await verify.Handle(new(emails.Token!), default)).IsFailure);
    }

    [Fact]
    public async Task Password_reset_checks_expiry_and_consumes_the_token()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var customer = new User("CUSTOMER@EXAMPLE.TEST", "Test", "Customer", "old-password", UserRole.Customer);
        context.Users.Add(customer);
        await context.SaveChangesAsync();
        var emails = new AccountEmails();
        var clock = new Clock();
        var forgot = new ForgotStorePasswordCommandHandler(context, emails, clock);
        var reset = new ResetStorePasswordCommandHandler(context, new PasswordHasher(), clock);

        Assert.True((await forgot.Handle(new(customer.Email), default)).IsSuccess);
        clock.UtcNow = clock.UtcNow.AddMinutes(31);
        Assert.True((await reset.Handle(new(emails.Token!, "new-password"), default)).IsFailure);
        Assert.Equal("old-password", customer.PasswordHash);

        await forgot.Handle(new(customer.Email), default);
        Assert.True((await reset.Handle(new(emails.Token!, "new-password"), default)).IsSuccess);
        Assert.Equal("new-password", customer.PasswordHash);
        Assert.True((await reset.Handle(new(emails.Token!, "another-password"), default)).IsFailure);
    }

    [Fact]
    public async Task Unknown_email_does_not_disclose_account_existence_or_send_mail()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var emails = new AccountEmails();
        Result result = await new ForgotStorePasswordCommandHandler(context, emails, new Clock())
            .Handle(new("unknown@example.test"), default);
        Assert.True(result.IsSuccess);
        Assert.Null(emails.Token);
    }

    [Fact]
    public async Task Missing_email_configuration_does_not_create_an_account()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var register = new RegisterStoreAccountCommandHandler(
            new RegisterStoreCustomerCommandHandler(context, new PasswordHasher()), context,
            new AccountEmails { IsConfigured = false }, new Clock());
        Result result = await register.Handle(new("customer@example.test", "Test", "Customer", "password"), default);
        Assert.Equal("Store.EmailUnavailable", result.Error.Code);
        Assert.Empty(await context.Users.ToListAsync());
    }

    private sealed class Clock : IDateTimeProvider
    {
        public DateTime UtcNow { get; set; } = DateTime.UtcNow;
    }

    private sealed class PasswordHasher : IPasswordHasher
    {
        public string Hash(string password) => password;
        public bool Verify(string password, string passwordHash) => password == passwordHash;
    }

    private sealed class AccountEmails : IStoreAccountEmailSender
    {
        public bool IsConfigured { get; init; } = true;
        public string? Token { get; private set; }
        public Task SendVerificationAsync(string email, string firstName, string token, CancellationToken cancellationToken)
        {
            Token = token;
            return Task.CompletedTask;
        }
        public Task SendPasswordResetAsync(string email, string firstName, string token, CancellationToken cancellationToken) =>
            SendVerificationAsync(email, firstName, token, cancellationToken);
    }
}
