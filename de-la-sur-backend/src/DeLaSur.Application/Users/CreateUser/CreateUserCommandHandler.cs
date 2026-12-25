using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Users.Manage;

internal sealed class CreateUserCommandHandler(IApplicationDbContext context, IPasswordHasher passwordHasher)
    : ICommandHandler<CreateUserCommand, int>
{
    public async Task<Result<int>> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        string email = command.Email.Trim();
        if (await context.Users.AnyAsync(user => user.Email == email, cancellationToken))
        {
            return Result.Failure<int>(UserErrors.EmailNotUnique);
        }

        UserRole[] roles = command.Roles.Select(Enum.Parse<UserRole>).Distinct().ToArray();
        var user = new User(email, command.FirstName, command.LastName, passwordHasher.Hash(command.Password), roles[0]);
        user.SetRoles(roles);
        context.Users.Add(user);
        await context.SaveChangesAsync(cancellationToken);
        return user.Id;
    }
}
