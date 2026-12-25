using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Users;

public static class UserErrors
{
    public static Error NotFound(int userId) => Error.NotFound(
        "Users.NotFound",
        $"The user with the Id = '{userId}' was not found");

    public static Error Unauthorized() => Error.Failure(
        "Users.Unauthorized",
        "You are not authorized to perform this action.");

    public static readonly Error NotFoundByEmail = Error.NotFound(
        "Users.NotFoundByEmail",
        "The user with the specified email was not found");

    public static readonly Error EmailNotUnique = Error.Conflict(
        "Users.EmailNotUnique",
        "The provided email is not unique");


    public static readonly Error CannotDeactivateCurrentUser = Error.Conflict(
        "Users.CannotDeactivateCurrentUser",
        "You cannot deactivate your own user.");

    public static readonly Error LastActiveAdmin = Error.Conflict(
        "Users.LastActiveAdmin",
        "At least one active administrator is required.");
    public static readonly Error RegistrationRequiresAdmin = Error.Conflict(
        "Users.RegistrationRequiresAdmin",
        "Only an administrator can register additional users.");
    public static readonly Error InvalidRefreshToken = Error.Failure(
        "Users.InvalidRefreshToken",
        "The refresh token is invalid or expired.");
}
