using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Users;

public sealed record UserRegisteredDomainEvent(string Email, string FirstName) : IDomainEvent;
