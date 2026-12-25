using FluentValidation;

namespace DeLaSur.Application.Purchasing.Update;

internal sealed class UpdatePurchaseCommandValidator : AbstractValidator<UpdatePurchaseCommand>
{
    public UpdatePurchaseCommandValidator()
    {
        RuleFor(x => x.PurchaseId).GreaterThan(0);
        RuleFor(x => x.SupplierId).GreaterThan(0);
        RuleFor(x => x.PurchaseDate).NotEmpty();

        RuleFor(x => x.DocumentType).NotEmpty().MaximumLength(30);
        RuleFor(x => x.DocumentNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Currency).NotEmpty().Length(3).Matches("^[A-Z]{3}$");
        RuleFor(x => x.ExchangeRate).GreaterThan(0);
        RuleFor(x => x.PaymentTerm).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Status).Must(x => x is "Pending" or "Confirmed" or "Cancelled");
        RuleFor(x => x.DueDate).NotNull().When(x => x.PaymentTerm == "Credit");
        RuleFor(x => x.Notes).MaximumLength(500);
        RuleFor(x => x.Discount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Tax).GreaterThanOrEqualTo(0);
        RuleFor(x => x.OtherCosts).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Items).NotEmpty();
        RuleFor(x => x.Items)
            .Must(HaveDistinctVariants)
            .WithMessage("Purchase items cannot repeat the same article, dimensions and carat.");

        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(x => x.ItemId).GreaterThan(0);
            item.RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            item.RuleFor(x => x.Length).GreaterThanOrEqualTo(0).PrecisionScale(10, 2, true);
            item.RuleFor(x => x.Width).GreaterThanOrEqualTo(0).PrecisionScale(10, 2, true);
            item.RuleFor(x => x.Height).GreaterThanOrEqualTo(0).PrecisionScale(10, 2, true);
            item.RuleFor(x => x.Carat).GreaterThanOrEqualTo(0).PrecisionScale(10, 2, true);
            item.RuleFor(x => x.Quantity).GreaterThan(0);
            item.RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        });
    }

    private static bool HaveDistinctVariants(List<UpdatePurchaseItemCommand>? items) =>
        items is not null && items.Select(x => new ItemVariantKey(x.ItemId, x.Length, x.Width, x.Height, x.Carat)).ToHashSet().Count == items.Count;
}
