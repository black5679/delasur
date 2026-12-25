using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.ElectronicInvoicing;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Billing;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Billing.Issue;

internal sealed class IssueElectronicInvoiceCommandHandler(
    IApplicationDbContext context,
    IElectronicInvoiceProvider provider)
    : ICommandHandler<IssueElectronicInvoiceCommand, IssueElectronicInvoiceResponse>
{
    public async Task<Result<IssueElectronicInvoiceResponse>> Handle(
        IssueElectronicInvoiceCommand command,
        CancellationToken cancellationToken)
    {
        bool alreadyExists = await context.ElectronicInvoices.AsNoTracking().AnyAsync(
            invoice => invoice.Series == command.Series && invoice.Number == command.Number,
            cancellationToken);
        if (alreadyExists)
        {
            return Result.Failure<IssueElectronicInvoiceResponse>(
                ElectronicInvoiceErrors.AlreadyExists(command.Series, command.Number));
        }

        var request = new ElectronicInvoiceSubmissionRequest(
            command.Type,
            command.Series,
            command.Number,
            command.CustomerDocumentNumber,
            command.CustomerName,
            command.Total,
            command.TaxTotal,
            [new ElectronicInvoiceLine(0, $"Comprobante {command.Series}-{command.Number}", 1, command.Total)]);

        var invoice = new ElectronicInvoice(
            command.Type,
            command.Series,
            command.Number,
            command.CustomerDocumentNumber,
            command.CustomerName,
            command.Total,
            command.TaxTotal,
            ElectronicInvoiceStatusCode.Processing,
            "Reserved for electronic invoice submission.",
            null);

        context.ElectronicInvoices.Add(invoice);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException)
        {
            context.ElectronicInvoices.Remove(invoice);
            bool duplicate = await context.ElectronicInvoices.AsNoTracking().AnyAsync(
                existing => existing.Series == command.Series && existing.Number == command.Number,
                cancellationToken);
            if (duplicate)
            {
                return Result.Failure<IssueElectronicInvoiceResponse>(
                    ElectronicInvoiceErrors.AlreadyExists(command.Series, command.Number));
            }

            throw;
        }

        ElectronicInvoiceSubmission submission;
        try
        {
            submission = await provider.SubmitAsync(request, cancellationToken);
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            invoice.SetSubmission(ElectronicInvoiceStatusCode.Rejected,
                "The electronic invoice provider could not be reached.", null);
            await context.SaveChangesAsync(cancellationToken);
            return Result.Failure<IssueElectronicInvoiceResponse>(ElectronicInvoiceErrors.ProviderUnavailable);
        }

        invoice.SetSubmission(submission.Status, submission.Message, submission.DocumentReference);
        await context.SaveChangesAsync(cancellationToken);

        return new IssueElectronicInvoiceResponse(
            invoice.Id,
            invoice.Status,
            invoice.ProviderMessage,
            invoice.ProviderDocumentReference);
    }
}

