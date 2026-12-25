using DeLaSur.Application.Abstractions.Messaging;
using FluentValidation;

namespace DeLaSur.Application.RawMaterials.RegisterGem;

public sealed record RegisterGemCommand(
    int ClarityId, int ColorId, int CutId, int GemSubcategoryId,
    string Name, string? Description) : ICommand<int>;

internal sealed class RegisterGemCommandValidator : AbstractValidator<RegisterGemCommand>
{
    public RegisterGemCommandValidator()
    {
        RuleFor(command => command.ClarityId).GreaterThan(0);
        RuleFor(command => command.ColorId).GreaterThan(0);
        RuleFor(command => command.CutId).GreaterThan(0);
        RuleFor(command => command.GemSubcategoryId).GreaterThan(0);
        RuleFor(command => command.Name).NotEmpty().MaximumLength(100);
        RuleFor(command => command.Description).MaximumLength(500);
    }
}