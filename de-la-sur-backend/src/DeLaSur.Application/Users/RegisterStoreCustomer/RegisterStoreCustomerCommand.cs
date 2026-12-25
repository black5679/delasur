using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Users.Store;

public sealed record RegisterStoreCustomerCommand(
    string Email,
    string FirstName,
    string LastName,
    string Password) : ICommand;
