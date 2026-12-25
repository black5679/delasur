using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Users.Register;

internal sealed class RegisterUserCommandHandler(
    IApplicationDbContext context,
    IPasswordHasher passwordHasher,
    IUserContext userContext)
    : ICommandHandler<RegisterUserCommand>
{
    public async Task<Result> Handle(RegisterUserCommand command, CancellationToken cancellationToken)
    {
        if (await context.Users.AnyAsync(u => u.Email == command.Email, cancellationToken))
        {
            return Result.Failure<Guid>(UserErrors.EmailNotUnique);
        }

        bool hasUsers = await context.Users.AnyAsync(cancellationToken);
        UserRole role = UserRole.Admin;

        if (hasUsers)
        {
            if (!userContext.IsAuthenticated)
            {
                return Result.Failure(UserErrors.RegistrationRequiresAdmin);
            }

            bool requesterIsAdmin = await context.Users
                .AnyAsync(user => user.Id == userContext.UserId && user.Roles.Any(role => role.Role == UserRole.Admin), cancellationToken);

            if (!requesterIsAdmin)
            {
                return Result.Failure(UserErrors.RegistrationRequiresAdmin);
            }

            role = UserRole.Operator;
        }

        var user = new User
        (
            command.Email,
            command.FirstName,
            command.LastName,
            passwordHasher.Hash(command.Password),
            role
        );

        user.Raise(new UserRegisteredDomainEvent(user.Email, user.FirstName));

        context.Users.Add(user);

        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
