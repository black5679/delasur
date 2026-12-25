using FluentValidation;

namespace DeLaSur.Application.Manufacturing.Update;

internal sealed class UpdateManufacturingOrderCommandValidator
    : AbstractValidator<UpdateManufacturingOrderCommand>
{
    public UpdateManufacturingOrderCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.ProductId).GreaterThan(0);
        RuleFor(x => x.DestinationVaultId).GreaterThan(0);
        RuleFor(x => x.Quantity).GreaterThan(0);
        RuleFor(x => x.Materials).NotEmpty()
            .Must(x => x.Select(material => material.ItemStockId).Distinct().Count() == x.Count);
        RuleForEach(x => x.Materials).ChildRules(line =>
        {
            line.RuleFor(x => x.ItemStockId).GreaterThan(0);
            line.RuleFor(x => x.Quantity).GreaterThan(0);
        });
        RuleFor(x => x.Notes).MaximumLength(500);
    }
}
