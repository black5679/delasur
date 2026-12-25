using DeLaSur.Application.Abstractions.Authentication;
using Microsoft.AspNetCore.Http;

namespace DeLaSur.Infrastructure.Authentication;

public sealed class UserContext : IUserContext
{
    public sealed class UserContextUnavailableException : Exception
    {
        public UserContextUnavailableException() : base("User context is unavailable")
        {
        }
    }

    private readonly IHttpContextAccessor _httpContextAccessor;

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated is true;
    public int UserId => GetUserId();

    public UserContext(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private int GetUserId()
    {
        int? id = (_httpContextAccessor
            .HttpContext?
            .User?
            .GetUserId()) ?? throw new UserContextUnavailableException();

        return id.Value;
    }
}
