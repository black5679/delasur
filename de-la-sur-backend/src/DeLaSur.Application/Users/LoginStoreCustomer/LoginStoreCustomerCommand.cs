using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Users.Store;

public sealed record LoginStoreCustomerCommand(string Email, string Password) : ICommand<string>;
