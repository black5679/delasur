using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Users.Register;

public sealed record RegisterUserCommand(string Email, string FirstName, string LastName, string Password)
    : ICommand;
