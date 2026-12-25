using FluentValidation;

namespace DeLaSur.Application.SlotTypes.Create;

internal sealed class CreateSlotTypeCommandValidator : AbstractValidator<CreateSlotTypeCommand>
{
    public CreateSlotTypeCommandValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.MaterialType).Must(x => x is "Gem" or "Metal");
    }
}
