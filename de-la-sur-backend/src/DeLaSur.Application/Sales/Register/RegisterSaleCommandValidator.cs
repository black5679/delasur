using FluentValidation;

namespace DeLaSur.Application.Sales.Register;

internal sealed class RegisterSaleCommandValidator : AbstractValidator<RegisterSaleCommand>
{
    public RegisterSaleCommandValidator()
    {
        RuleFor(sale => sale.InvoiceType).IsInEnum();
        RuleFor(sale => sale.Series).NotEmpty().MaximumLength(4);
        RuleFor(sale => sale.Number).GreaterThanOrEqualTo(0);
        RuleFor(sale => sale.CustomerDocumentNumber).NotEmpty().MaximumLength(15);
        RuleFor(sale => sale.CustomerName).NotEmpty().MaximumLength(200);
        RuleFor(sale => sale.PaymentReference).MaximumLength(255);
        RuleFor(sale => sale.Items).NotEmpty();
        RuleFor(sale => sale.Items)
            .Must(HaveDistinctStockIds)
            .WithMessage("Sale items cannot contain duplicate ItemStockId values.");

        RuleForEach(sale => sale.Items).ChildRules(item =>
        {
            item.RuleFor(line => line.ItemStockId).GreaterThan(0);
            item.RuleFor(line => line.Quantity).GreaterThan(0);
            item.RuleFor(line => line.UnitPrice).GreaterThan(0).When(line => line.UnitPrice.HasValue);
        });
    }

    private static bool HaveDistinctStockIds(List<RegisterSaleItemCommand>? items) =>
        items is not null && items.Select(item => item.ItemStockId).ToHashSet().Count == items.Count;
}


