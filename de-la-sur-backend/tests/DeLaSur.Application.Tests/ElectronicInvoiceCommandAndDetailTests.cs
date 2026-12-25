using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Abstractions.ElectronicInvoicing;
using DeLaSur.Application.Billing.Get;
using DeLaSur.Application.Billing.Issue;
using DeLaSur.Domain.Billing;
using DeLaSur.Infrastructure.Database;
using DeLaSur.Infrastructure.ElectronicInvoicing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Xunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
    Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class ElectronicInvoiceCommandAndDetailTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Issue_submits_and_persists_provider_result()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var provider = new RecordingInvoiceProvider(new ElectronicInvoiceSubmission(
            ElectronicInvoiceStatusCode.Accepted, "Aceptado", "document.pdf"));
        var command = new IssueElectronicInvoiceCommand(
            ElectronicInvoiceType.Invoice, "F001", 25, "20123456789", "Cliente Empresa", 118m, 18m);

        Result<IssueElectronicInvoiceResponse> result =
            await new IssueElectronicInvoiceCommandHandler(context, provider).Handle(command, default);

        context.ChangeTracker.Clear();
        ElectronicInvoice invoice = await context.ElectronicInvoices.SingleAsync();
        Assert.True(result.IsSuccess);
        Assert.Equal(ElectronicInvoiceStatusCode.Accepted, result.Value.Status);
        Assert.Equal("F001", provider.Request!.Series);
        Assert.Equal(25, provider.Request.Number);
        Assert.Equal(118m, Assert.Single(provider.Request.Items).UnitPrice);
        Assert.Equal("document.pdf", invoice.ProviderDocumentReference);
    }

    [Fact]
    public async Task Provider_failure_persists_rejection_without_leaving_a_processing_invoice()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var command = new IssueElectronicInvoiceCommand(
            ElectronicInvoiceType.Receipt, "B001", 1, "76543210", "Cliente", 50m, 9m);

        Result<IssueElectronicInvoiceResponse> result =
            await new IssueElectronicInvoiceCommandHandler(context, new ThrowingInvoiceProvider())
                .Handle(command, default);

        context.ChangeTracker.Clear();
        ElectronicInvoice invoice = await context.ElectronicInvoices.SingleAsync();
        Assert.True(result.IsFailure);
        Assert.Equal(ElectronicInvoiceErrors.ProviderUnavailable, result.Error);
        Assert.Equal(ElectronicInvoiceStatusCode.Rejected, invoice.Status);
    }

    [Fact]
    public async Task Atomic_claim_allows_only_one_worker_to_process_an_invoice()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var invoice = new ElectronicInvoice(ElectronicInvoiceType.Receipt, "B003", 15, "76543210",
            "Cliente", 50m, 9m, ElectronicInvoiceStatusCode.Pending, "Pendiente", null);
        context.ElectronicInvoices.Add(invoice);
        await context.SaveChangesAsync();
        DateTime claimedAt = new(2026, 9, 6, 12, 0, 0, DateTimeKind.Utc);

        int firstClaim = await ElectronicInvoiceProcessingService.TryClaimAsync(
            context, invoice.Id, claimedAt, default);
        int duplicateClaim = await ElectronicInvoiceProcessingService.TryClaimAsync(
            context, invoice.Id, claimedAt, default);

        Assert.Equal(1, firstClaim);
        Assert.Equal(0, duplicateClaim);
    }

    [Fact]
    public async Task Concurrent_manual_issue_is_rejected_before_a_second_provider_call()
    {
        var provider = new BlockingInvoiceProvider();
        var command = new IssueElectronicInvoiceCommand(
            ElectronicInvoiceType.Invoice, "F009", 30, "20123456789", "Cliente", 118m, 18m);
        await using ApplicationDbContext firstContext = database.CreateContext();
        Task<Result<IssueElectronicInvoiceResponse>> firstIssue =
            new IssueElectronicInvoiceCommandHandler(firstContext, provider).Handle(command, default);
        await provider.Started.Task.WaitAsync(TimeSpan.FromSeconds(5));

        await using ApplicationDbContext secondContext = database.CreateContext();
        Result<IssueElectronicInvoiceResponse> duplicate =
            await new IssueElectronicInvoiceCommandHandler(secondContext, provider).Handle(command, default);
        provider.Complete();
        Result<IssueElectronicInvoiceResponse> first = await firstIssue;

        Assert.True(first.IsSuccess);
        Assert.True(duplicate.IsFailure);
        Assert.Equal(ElectronicInvoiceErrors.AlreadyExists("F009", 30), duplicate.Error);
        Assert.Equal(1, provider.CallCount);
    }

    [Fact]
    public async Task Detail_maps_saved_invoice()
    {
        await using ApplicationDbContext context = database.CreateContext();
        var invoice = new ElectronicInvoice(ElectronicInvoiceType.Invoice, "F002", 10, "20123456789",
            "Cliente", 200m, 36m, ElectronicInvoiceStatusCode.Processing, "Procesando", "reference.xml");
        context.ElectronicInvoices.Add(invoice);
        await context.SaveChangesAsync();

        Result<ElectronicInvoiceResponse> result = await new GetElectronicInvoiceByIdQueryHandler(context)
            .Handle(new GetElectronicInvoiceByIdQuery(invoice.Id), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(invoice.Id, result.Value.Id);
        Assert.Equal(ElectronicInvoiceStatusCode.Processing, result.Value.Status);
        Assert.Equal("reference.xml", result.Value.DocumentReference);
    }

    [Fact]
    public async Task Detail_returns_not_found_for_unknown_invoice()
    {
        await using ApplicationDbContext context = database.CreateContext();

        Result<ElectronicInvoiceResponse> result = await new GetElectronicInvoiceByIdQueryHandler(context)
            .Handle(new GetElectronicInvoiceByIdQuery(999), default);

        Assert.True(result.IsFailure);
        Assert.Equal(ElectronicInvoiceErrors.NotFound(999), result.Error);
    }

    [Fact]
    public async Task Worker_consults_existing_document_until_accepted_without_resubmitting()
    {
        await using (ApplicationDbContext context = database.CreateContext())
        {
            context.ElectronicInvoices.Add(new ElectronicInvoice(ElectronicInvoiceType.Receipt, "B001", 5,
                "76543210", "Cliente", 118m, 18m, ElectronicInvoiceStatusCode.Pending, "Pendiente", "document-link"));
            await context.SaveChangesAsync();
        }
        var provider = new ConsultingProvider();
        var services = new ServiceCollection();
        services.AddScoped(_ => database.CreateContext());
        services.AddSingleton<IElectronicInvoiceProvider>(provider);
        await using ServiceProvider container = services.BuildServiceProvider();
        using var worker = new ElectronicInvoiceProcessingService(container.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<ElectronicInvoiceProcessingService>.Instance);
        await worker.ProcessPendingInvoicesAsync(default);
        await using (ApplicationDbContext context = database.CreateContext())
        {
            ElectronicInvoice invoice = await context.ElectronicInvoices.SingleAsync();
            Assert.Equal(ElectronicInvoiceStatusCode.Pending, invoice.Status);
            Assert.Equal("document-link", invoice.ProviderDocumentReference);
        }
        await worker.ProcessPendingInvoicesAsync(default);
        Assert.Equal(1, provider.Consultations);
        await using (ApplicationDbContext context = database.CreateContext())
        {
            await context.ElectronicInvoices.ExecuteUpdateAsync(setters =>
                setters.SetProperty(invoice => invoice.UpdatedAt, DateTime.UtcNow.AddMinutes(-2)));
        }
        await worker.ProcessPendingInvoicesAsync(default);
        await using (ApplicationDbContext context = database.CreateContext())
        {
            Assert.Equal(ElectronicInvoiceStatusCode.Accepted, (await context.ElectronicInvoices.SingleAsync()).Status);
        }
        Assert.Equal(2, provider.Consultations);
    }

    private sealed class ConsultingProvider : IElectronicInvoiceProvider
    {
        public int Consultations { get; private set; }
        public Task<ElectronicInvoiceSubmission> SubmitAsync(ElectronicInvoiceSubmissionRequest request, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("Existing documents must never be resubmitted.");
        public Task<ElectronicInvoiceSubmission> ConsultAsync(ElectronicInvoiceType type, string series, int number, CancellationToken cancellationToken)
        {
            Assert.Equal("B001", series);
            Assert.Equal(5, number);
            Consultations++;
            if (Consultations == 1) { throw new HttpRequestException("Temporary provider failure"); }
            return Task.FromResult(new ElectronicInvoiceSubmission(ElectronicInvoiceStatusCode.Accepted, "Aceptado", null));
        }
    }

    private sealed class RecordingInvoiceProvider(ElectronicInvoiceSubmission submission)
        : IElectronicInvoiceProvider
    {
        public ElectronicInvoiceSubmissionRequest? Request { get; private set; }

        public Task<ElectronicInvoiceSubmission> ConsultAsync(ElectronicInvoiceType type, string series, int number, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<ElectronicInvoiceSubmission> SubmitAsync(
            ElectronicInvoiceSubmissionRequest request, CancellationToken cancellationToken)
        {
            Request = request;
            return Task.FromResult(submission);
        }
    }

    private sealed class ThrowingInvoiceProvider : IElectronicInvoiceProvider
    {
        public Task<ElectronicInvoiceSubmission> ConsultAsync(ElectronicInvoiceType type, string series, int number, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<ElectronicInvoiceSubmission> SubmitAsync(
            ElectronicInvoiceSubmissionRequest request, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("Provider unavailable");
    }

    private sealed class BlockingInvoiceProvider : IElectronicInvoiceProvider
    {
        private readonly TaskCompletionSource completion = new(
            TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource Started { get; } = new(
            TaskCreationOptions.RunContinuationsAsynchronously);
        public int CallCount { get; private set; }

        public Task<ElectronicInvoiceSubmission> ConsultAsync(ElectronicInvoiceType type, string series, int number, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public async Task<ElectronicInvoiceSubmission> SubmitAsync(
            ElectronicInvoiceSubmissionRequest request, CancellationToken cancellationToken)
        {
            CallCount++;
            Started.TrySetResult();
            await completion.Task.WaitAsync(cancellationToken);
            return new ElectronicInvoiceSubmission(
                ElectronicInvoiceStatusCode.Accepted, "Aceptado", "document.pdf");
        }

        public void Complete() => completion.TrySetResult();
    }
}
