using FluentValidation;

namespace DeLaSur.Application.Products;

internal sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Sku).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Collection).MaximumLength(100);
        RuleFor(x => x.Subtype).MaximumLength(50);
        RuleFor(x => x.GemConfiguration)
            .Must(x => x is "None" or "Center" or "Sides" or "CenterAndSides" or "Custom");
        RuleFor(x => x.Description).MaximumLength(500);
        RuleFor(x => x.ProductTypeId).GreaterThan(0);
        RuleFor(x => x.Materials).NotEmpty();
        RuleForEach(x => x.Materials).ChildRules(line =>
        {
            line.RuleFor(x => x.ItemId).GreaterThan(0);
            line.RuleFor(x => x.Quantity).GreaterThan(0);
            line.RuleFor(x => x.SlotTypeId).GreaterThan(0);
            ProductRecipeSlotValidation.ValidateRecipeSlot(line);
        });
    }
}
