using FluentValidation;

namespace DeLaSur.Application.Products;

internal static class ProductRecipeSlotValidation
{
    public static void ValidateRecipeSlot(InlineValidator<ProductMaterialInput> line)
    {
        line.RuleFor(x => x.SlotName).NotEmpty().MaximumLength(100);
        line.RuleFor(x => x.EstimatedWeight).GreaterThan(0);
        line.RuleFor(x => x.WeightUnit).Must(x => x is "Gram" or "Carat");
        line.RuleFor(x => x.WastePercentage).InclusiveBetween(0, 100);
        line.RuleFor(x => x.Position).MaximumLength(100);
        line.RuleFor(x => x.Shape).MaximumLength(50);
        line.RuleFor(x => x.Length).GreaterThan(0).When(x => x.Length.HasValue);
        line.RuleFor(x => x.Width).GreaterThan(0).When(x => x.Width.HasValue);
    }
}
