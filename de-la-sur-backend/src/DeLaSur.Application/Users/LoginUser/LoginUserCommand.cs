using DeLaSur.Application.Abstractions.Messaging;

namespace DeLaSur.Application.Users.Login;

public sealed record AuthenticationResult(string AccessToken, string RefreshToken, DateTime RefreshTokenExpiresAt);

public sealed record LoginUserCommand(string Email, string Password) : ICommand<AuthenticationResult>;
