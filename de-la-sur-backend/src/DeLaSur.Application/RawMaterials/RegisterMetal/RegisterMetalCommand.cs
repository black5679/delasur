using DeLaSur.Application.Abstractions.Messaging;
using FluentValidation;

namespace DeLaSur.Application.RawMaterials.RegisterMetal;

public sealed record RegisterMetalCommand(
    int ColorId, int PurityId, int MetalSubcategoryId,
    string Name, string? Description) : ICommand<int>;

internal sealed class RegisterMetalCommandValidator : AbstractValidator<RegisterMetalCommand>
{
    public RegisterMetalCommandValidator()
    {
        RuleFor(command => command.ColorId).GreaterThan(0);
        RuleFor(command => command.PurityId).GreaterThan(0);
        RuleFor(command => command.MetalSubcategoryId).GreaterThan(0);
        RuleFor(command => command.Name).NotEmpty().MaximumLength(100);
        RuleFor(command => command.Description).MaximumLength(500);
    }
}