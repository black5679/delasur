using FluentValidation;

namespace DeLaSur.Application.Billing.Issue;

internal sealed class IssueElectronicInvoiceCommandValidator : AbstractValidator<IssueElectronicInvoiceCommand>
{
    public IssueElectronicInvoiceCommandValidator()
    {
        RuleFor(invoice => invoice.Series).NotEmpty().MaximumLength(4);
        RuleFor(invoice => invoice.Number).GreaterThan(0);
        RuleFor(invoice => invoice.CustomerDocumentNumber).NotEmpty().MaximumLength(15);
        RuleFor(invoice => invoice.CustomerName).NotEmpty().MaximumLength(200);
        RuleFor(invoice => invoice.Total).GreaterThan(0);
        RuleFor(invoice => invoice.TaxTotal).GreaterThanOrEqualTo(0).LessThanOrEqualTo(invoice => invoice.Total);
    }
}
