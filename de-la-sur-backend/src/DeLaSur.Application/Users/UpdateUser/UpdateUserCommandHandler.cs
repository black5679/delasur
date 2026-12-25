using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Users.Manage;

internal sealed class UpdateUserCommandHandler(IApplicationDbContext context, IPasswordHasher passwordHasher, IUserContext userContext)
    : ICommandHandler<UpdateUserCommand>
{
    public async Task<Result> Handle(UpdateUserCommand command, CancellationToken cancellationToken)
    {
        User? user = await context.Users.Include(value => value.Roles).SingleOrDefaultAsync(value => value.Id == command.Id, cancellationToken);
        if (user is null)
        {
            return Result.Failure(UserErrors.NotFound(command.Id));
        }

        string email = command.Email.Trim();
        if (await context.Users.AnyAsync(value => value.Id != command.Id && value.Email == email, cancellationToken))
        {
            return Result.Failure(UserErrors.EmailNotUnique);
        }
        if (command.Id == userContext.UserId && !command.IsActive)
        {
            return Result.Failure(UserErrors.CannotDeactivateCurrentUser);
        }

        UserRole[] roles = command.Roles.Select(Enum.Parse<UserRole>).Distinct().ToArray();
        if (user.HasRole(UserRole.Admin) && user.IsActive && (!roles.Contains(UserRole.Admin) || !command.IsActive))
        {
            bool anotherAdmin = await context.Users.AnyAsync(value => value.Id != command.Id && value.Roles.Any(role => role.Role == UserRole.Admin) && value.IsActive, cancellationToken);
            if (!anotherAdmin)
            {
                return Result.Failure(UserErrors.LastActiveAdmin);
            }
        }

        string? passwordHash = string.IsNullOrWhiteSpace(command.Password) ? null : passwordHasher.Hash(command.Password);
        user.Update(email, command.FirstName, command.LastName, command.IsActive, passwordHash);
        user.SetRoles(roles);
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
