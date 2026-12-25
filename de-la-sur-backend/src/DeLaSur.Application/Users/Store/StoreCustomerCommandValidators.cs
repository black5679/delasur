using FluentValidation;

namespace DeLaSur.Application.Users.Store;

internal sealed class RegisterStoreCustomerCommandValidator : AbstractValidator<RegisterStoreCustomerCommand>
{
    public RegisterStoreCustomerCommandValidator()
    {
        RuleFor(command => command.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(command => command.LastName).NotEmpty().MaximumLength(100);
        RuleFor(command => command.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(command => command.Password).NotEmpty().MinimumLength(8).MaximumLength(100);
    }
}

internal sealed class LoginStoreCustomerCommandValidator : AbstractValidator<LoginStoreCustomerCommand>
{
    public LoginStoreCustomerCommandValidator()
    {
        RuleFor(command => command.Email).NotEmpty().EmailAddress();
        RuleFor(command => command.Password).NotEmpty();
    }
}