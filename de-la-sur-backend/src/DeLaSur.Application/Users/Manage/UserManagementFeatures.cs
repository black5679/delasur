using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Users.Manage;

internal sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(command => command.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(command => command.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(command => command.LastName).NotEmpty().MaximumLength(100);
        RuleFor(command => command.Password).NotEmpty().MinimumLength(8);
        RuleFor(command => command.Roles).NotEmpty().Must(HaveValidDistinctRoles);
    }

    private static bool HaveValidDistinctRoles(List<string> roles) =>
        roles.Distinct(StringComparer.Ordinal).Count() == roles.Count
        && roles.All(role => Enum.TryParse(role, out UserRole parsedRole) && Enum.IsDefined(parsedRole));
}

internal sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(command => command.Id).GreaterThan(0);
        RuleFor(command => command.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(command => command.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(command => command.LastName).NotEmpty().MaximumLength(100);
        RuleFor(command => command.Password).MinimumLength(8).When(command => !string.IsNullOrWhiteSpace(command.Password));
        RuleFor(command => command.Roles).NotEmpty().Must(HaveValidDistinctRoles);
    }

    private static bool HaveValidDistinctRoles(List<string> roles) =>
        roles.Distinct(StringComparer.Ordinal).Count() == roles.Count
        && roles.All(role => Enum.TryParse(role, out UserRole parsedRole) && Enum.IsDefined(parsedRole));
}
