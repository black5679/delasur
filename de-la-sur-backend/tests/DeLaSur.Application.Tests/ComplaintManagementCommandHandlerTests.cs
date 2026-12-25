using System.Diagnostics.CodeAnalysis;
using DeLaSur.Application.Abstractions.Email;
using DeLaSur.Application.Complaints;
using DeLaSur.Domain.Complaints;
using DeLaSur.Infrastructure.Database;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace DeLaSur.Application.Tests;

[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable",
    Justification = "xUnit disposes the fixture through IAsyncLifetime.")]
public sealed class ComplaintManagementCommandHandlerTests : IAsyncLifetime
{
    private readonly SqliteApplicationDbContextFactory database = new();

    public Task InitializeAsync() => database.InitializeAsync();
    public Task DisposeAsync() => database.DisposeAsync().AsTask();

    [Fact]
    public async Task Response_is_persisted_and_customer_is_notified()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Complaint complaint = await CreateComplaint(context);
        var emailSender = new RecordingEmailSender();

        Result result = await new RespondComplaintCommandHandler(
                context, emailSender, NullLogger<RespondComplaintCommandHandler>.Instance)
            .Handle(new RespondComplaintCommand(complaint.Id, "  Su solicitud fue atendida.  "), default);

        context.ChangeTracker.Clear();
        Complaint storedComplaint = await context.Complaints.SingleAsync(x => x.Id == complaint.Id);
        Assert.True(result.IsSuccess);
        Assert.Equal("Su solicitud fue atendida.", storedComplaint.ProviderResponse);
        Assert.Equal("Answered", storedComplaint.Status);
        Assert.NotNull(storedComplaint.RespondedAt);
        Assert.Equal(complaint.Email, emailSender.Recipient);
    }

    [Fact]
    public async Task Email_failure_does_not_rollback_complaint_response()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Complaint complaint = await CreateComplaint(context);

        Result result = await new RespondComplaintCommandHandler(
                context, new ThrowingEmailSender(), NullLogger<RespondComplaintCommandHandler>.Instance)
            .Handle(new RespondComplaintCommand(complaint.Id, "Respuesta registrada"), default);

        context.ChangeTracker.Clear();
        Assert.True(result.IsSuccess);
        Assert.Equal("Respuesta registrada",
            (await context.Complaints.SingleAsync(x => x.Id == complaint.Id)).ProviderResponse);
    }

    [Fact]
    public async Task Active_status_is_applied_and_customer_is_notified()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Complaint complaint = await CreateComplaint(context);
        context.ComplaintStatuses.Add(new ComplaintStatus("IN_REVIEW", "En revisión", 2, false));
        await context.SaveChangesAsync();
        var emailSender = new RecordingEmailSender();

        Result result = await new ChangeComplaintStatusCommandHandler(
                context, emailSender, NullLogger<ChangeComplaintStatusCommandHandler>.Instance)
            .Handle(new ChangeComplaintStatusCommand(complaint.Id, "IN_REVIEW"), default);

        context.ChangeTracker.Clear();
        Assert.True(result.IsSuccess);
        Assert.Equal("IN_REVIEW", (await context.Complaints.SingleAsync(x => x.Id == complaint.Id)).Status);
        Assert.Contains(System.Net.WebUtility.HtmlEncode("En revisión"), emailSender.Html);
    }

    [Fact]
    public async Task Unknown_status_is_rejected_without_changing_complaint()
    {
        await using ApplicationDbContext context = database.CreateContext();
        Complaint complaint = await CreateComplaint(context);

        Result result = await new ChangeComplaintStatusCommandHandler(
                context, new RecordingEmailSender(), NullLogger<ChangeComplaintStatusCommandHandler>.Instance)
            .Handle(new ChangeComplaintStatusCommand(complaint.Id, "UNKNOWN"), default);

        context.ChangeTracker.Clear();
        Assert.True(result.IsFailure);
        Assert.Equal("Complaints.StatusNotFound", result.Error.Code);
        Assert.Equal("Pending", (await context.Complaints.SingleAsync(x => x.Id == complaint.Id)).Status);
    }

    private static async Task<Complaint> CreateComplaint(ApplicationDbContext context)
    {
        var complaint = new Complaint(
            "Cliente Prueba", "DNI", "76543210", "Lima", "999999999", "cliente@example.com",
            false, null, null, null, null, "Product", "Anillo", 100m, "Claim",
            "El producto presenta un defecto.", "Solicito el cambio del producto.");
        context.Complaints.Add(complaint);
        await context.SaveChangesAsync();
        return complaint;
    }

    private sealed class RecordingEmailSender : IEmailSender
    {
        public string? Recipient { get; private set; }
        public string Html { get; private set; } = string.Empty;

        public Task SendAsync(string recipient, string subject, string html, CancellationToken cancellationToken)
        {
            Recipient = recipient;
            Html = html;
            return Task.CompletedTask;
        }
    }

    private sealed class ThrowingEmailSender : IEmailSender
    {
        public Task SendAsync(string recipient, string subject, string html, CancellationToken cancellationToken) =>
            throw new InvalidOperationException("Email provider unavailable");
    }
}
