using DeLaSur.Application.Abstractions.ElectronicInvoicing;
using DeLaSur.Domain.Billing;
using DeLaSur.Domain.Sales;
using DeLaSur.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DeLaSur.Infrastructure.ElectronicInvoicing;

internal sealed class ElectronicInvoiceProcessingService(
    IServiceScopeFactory scopeFactory,
    ILogger<ElectronicInvoiceProcessingService> logger) : BackgroundService
{
    private static readonly TimeSpan PollingInterval = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan ProcessingLease = TimeSpan.FromMinutes(30);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await RecoverInterruptedInvoicesAsync(stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessPendingInvoicesAsync(stoppingToken);
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "An unexpected error occurred while processing electronic invoices.");
            }

            await Task.Delay(PollingInterval, stoppingToken);
        }
    }

    private async Task RecoverInterruptedInvoicesAsync(CancellationToken cancellationToken)
    {
        using IServiceScope scope = scopeFactory.CreateScope();
        ApplicationDbContext context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        DateTime staleBefore = DateTime.UtcNow.Subtract(ProcessingLease);
        List<ElectronicInvoice> invoices = await context.ElectronicInvoices
            .Where(invoice => invoice.StatusId == ElectronicInvoice.GetStatusId(ElectronicInvoiceStatusCode.Processing))
            .Where(invoice => invoice.UpdatedAt == null || invoice.UpdatedAt < staleBefore)
            .ToListAsync(cancellationToken);

        foreach (ElectronicInvoice invoice in invoices)
        {
            invoice.MarkPending("Recovered after an interrupted invoice processing attempt.");
        }

        if (invoices.Count > 0)
        {
            await context.SaveChangesAsync(cancellationToken);
        }
    }

    internal async Task ProcessPendingInvoicesAsync(CancellationToken cancellationToken)
    {
        using IServiceScope scope = scopeFactory.CreateScope();
        ApplicationDbContext context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        IElectronicInvoiceProvider provider = scope.ServiceProvider.GetRequiredService<IElectronicInvoiceProvider>();
        DateTime retryBefore = DateTime.UtcNow.AddMinutes(-1);
        List<int> invoiceIds = await context.ElectronicInvoices.AsNoTracking()
            .Where(invoice => invoice.StatusId == ElectronicInvoice.GetStatusId(ElectronicInvoiceStatusCode.Pending))
            .Where(invoice => invoice.UpdatedAt == null || invoice.UpdatedAt < retryBefore)
            .OrderBy(invoice => invoice.UpdatedAt)
            .ThenBy(invoice => invoice.Id)
            .Take(10)
            .Select(invoice => invoice.Id)
            .ToListAsync(cancellationToken);

        foreach (int invoiceId in invoiceIds)
        {
            int claimed = await TryClaimAsync(context, invoiceId, DateTime.UtcNow, cancellationToken);
            if (claimed == 0)
            {
                continue;
            }

            ElectronicInvoice invoice = await context.ElectronicInvoices
                .SingleAsync(candidate => candidate.Id == invoiceId, cancellationToken);

            try
            {
                if (!string.IsNullOrWhiteSpace(invoice.ProviderDocumentReference))
                {
                    ElectronicInvoiceSubmission status = await provider.ConsultAsync(
                        invoice.Type, invoice.Series, invoice.Number, cancellationToken);
                    invoice.SetSubmission(status.Status, status.Message,
                        status.DocumentReference ?? invoice.ProviderDocumentReference);
                    await context.SaveChangesAsync(cancellationToken);
                    continue;
                }

                Sale? sale = invoice.SaleId is null
                    ? null
                    : await context.Sales.Include(entity => entity.Items)
                        .SingleOrDefaultAsync(entity => entity.Id == invoice.SaleId, cancellationToken);

                if (sale is null)
                {
                    invoice.SetSubmission(ElectronicInvoiceStatusCode.Rejected, "The related sale was not found.", null);
                }
                else
                {
                    var request = new ElectronicInvoiceSubmissionRequest(
                        invoice.Type,
                        invoice.Series,
                        invoice.Number,
                        invoice.CustomerDocumentNumber,
                        invoice.CustomerName,
                        invoice.Total,
                        invoice.TaxTotal,
                        sale.Items.Select(item => new ElectronicInvoiceLine(item.ItemId, item.Name, item.Quantity, item.UnitPrice)).ToArray());

                    ElectronicInvoiceSubmission submission = await provider.SubmitAsync(request, cancellationToken);
                    invoice.SetSubmission(submission.Status, submission.Message, submission.DocumentReference);
                }
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Electronic invoice {InvoiceId} will be retried.", invoice.Id);
                invoice.MarkPending("The provider could not be reached. The invoice will be retried.");
            }

            await context.SaveChangesAsync(cancellationToken);
        }
    }

    internal static Task<int> TryClaimAsync(
        ApplicationDbContext context,
        int invoiceId,
        DateTime claimedAt,
        CancellationToken cancellationToken) =>
        context.ElectronicInvoices
            .Where(invoice => invoice.Id == invoiceId
                && invoice.StatusId == ElectronicInvoice.GetStatusId(ElectronicInvoiceStatusCode.Pending))
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(invoice => invoice.StatusId,
                    ElectronicInvoice.GetStatusId(ElectronicInvoiceStatusCode.Processing))
                .SetProperty(invoice => invoice.UpdatedAt, claimedAt), cancellationToken);
}

