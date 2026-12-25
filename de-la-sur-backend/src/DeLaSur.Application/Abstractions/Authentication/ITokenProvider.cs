using DeLaSur.Domain.Users;

namespace DeLaSur.Application.Abstractions.Authentication;

public interface ITokenProvider
{
    string Create(User user);
    string CreateRefreshToken();
    string HashRefreshToken(string refreshToken);
    DateTime GetRefreshTokenExpiration();
}
