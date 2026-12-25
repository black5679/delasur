using FluentValidation;

namespace DeLaSur.Application.Pricing.Set;

internal sealed class SetItemStockPriceCommandValidator : AbstractValidator<SetItemStockPriceCommand>
{
    public SetItemStockPriceCommandValidator()
    {
        RuleFor(price => price.ItemStockId).GreaterThan(0);
        RuleFor(price => price.Amount).GreaterThan(0);
        RuleFor(price => price.Currency).NotEmpty().Length(3).Matches("^[A-Z]{3}$");
    }
}
