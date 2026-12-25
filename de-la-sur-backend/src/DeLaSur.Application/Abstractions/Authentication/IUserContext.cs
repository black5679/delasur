namespace DeLaSur.Application.Abstractions.Authentication;

public interface IUserContext
{
    bool IsAuthenticated { get; }
    int UserId { get; }
}
