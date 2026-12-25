using FluentValidation;

namespace DeLaSur.Application.SlotTypes.Update;

internal sealed class UpdateSlotTypeCommandValidator : AbstractValidator<UpdateSlotTypeCommand>
{
    public UpdateSlotTypeCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.MaterialType).Must(x => x is "Gem" or "Metal");
    }
}
