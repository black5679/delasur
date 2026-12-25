namespace DeLaSur.Application.Users.Get;

public sealed record GetUsersResponse(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string[] Roles,
    bool IsActive);