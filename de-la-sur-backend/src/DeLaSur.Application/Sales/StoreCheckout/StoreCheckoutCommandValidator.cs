using DeLaSur.Domain.Billing;
using FluentValidation;

namespace DeLaSur.Application.Sales.StoreCheckout;

internal sealed class StoreCheckoutCommandValidator : AbstractValidator<StoreCheckoutCommand>
{
    public StoreCheckoutCommandValidator()
    {
        RuleFor(command => command.InvoiceType).IsInEnum();
        RuleFor(command => command.CustomerDocumentNumber)
            .NotEmpty()
            .Matches("^[0-9]+$")
            .Must((command, document) => command.InvoiceType == ElectronicInvoiceType.Invoice
                ? document.Length == 11
                : document.Length == 8)
            .WithMessage("El documento debe tener 8 dígitos para boleta o 11 para factura.");
        RuleFor(command => command.Items).NotEmpty()
            .Must(items => items.Count <= 40).WithMessage("El carrito no puede contener más de 40 productos distintos.")
            .Must(items => items.Select(item => item.ItemStockId).Distinct().Count() == items.Count)
            .WithMessage("Los ítems de la venta no pueden estar duplicados.");
        RuleForEach(command => command.Items).ChildRules(item =>
        {
            item.RuleFor(value => value.ItemStockId).GreaterThan(0);
            item.RuleFor(value => value.Quantity).GreaterThan(0);
        });
    }
}
