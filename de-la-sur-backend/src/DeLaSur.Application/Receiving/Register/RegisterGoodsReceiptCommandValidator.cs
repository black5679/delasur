using FluentValidation;

namespace DeLaSur.Application.Receiving.Register;

internal sealed class RegisterGoodsReceiptCommandValidator : AbstractValidator<RegisterGoodsReceiptCommand>
{
    public RegisterGoodsReceiptCommandValidator()
    {
        RuleFor(x => x.PurchaseId)
            .GreaterThan(0)
            .WithMessage("PurchaseId must be greater than zero.");

        RuleFor(x => x.Items)
            .NotNull()
            .WithMessage("Items cannot be null.");

        RuleFor(x => x.Items)
            .NotEmpty()
            .WithMessage("At least one item is required.");

        RuleFor(x => x.Items)
            .Must(items => items is not null && items.Select(item => (item.PurchaseItemId, item.ItemId, item.VaultId)).ToHashSet().Count == items.Count)
            .WithMessage("Items cannot contain duplicate purchase line and vault combinations.");

        RuleForEach(x => x.Items)
            .ChildRules(items =>
            {
                items.RuleFor(x => x.PurchaseItemId).GreaterThan(0).When(x => x.PurchaseItemId.HasValue);

                items.RuleFor(x => x.ItemId)
                    .GreaterThan(0)
                    .WithMessage("ItemId must be greater than zero.");

                items.RuleFor(x => x.VaultId)
                    .GreaterThan(0)
                    .WithMessage("VaultId must be greater than zero.");

                items.RuleFor(x => x.Quantity)
                    .GreaterThan(0)
                    .WithMessage("Quantity must be greater than zero.");

                items.RuleFor(x => x.Price)
                    .GreaterThanOrEqualTo(0)
                    .WithMessage("Price must be greater than or equal to zero.");
            });
    }
}
