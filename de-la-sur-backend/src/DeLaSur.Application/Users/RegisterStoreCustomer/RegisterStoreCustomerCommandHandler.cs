using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Users.Store;

internal sealed class RegisterStoreCustomerCommandHandler(
    IApplicationDbContext context,
    IPasswordHasher passwordHasher) : ICommandHandler<RegisterStoreCustomerCommand>
{
    public async Task<Result> Handle(RegisterStoreCustomerCommand command, CancellationToken cancellationToken)
    {
        string normalizedEmail = command.Email.Trim().ToUpperInvariant();
        User? existingUser = await context.Users
            .Include(user => user.Roles)
            .SingleOrDefaultAsync(user => user.Email == normalizedEmail, cancellationToken);

        if (existingUser is not null)
        {
            if (existingUser.HasRole(UserRole.Customer))
            {
                return Result.Failure(UserErrors.EmailNotUnique);
            }
            if (!existingUser.IsActive || !passwordHasher.Verify(command.Password, existingUser.PasswordHash))
            {
                return Result.Failure(UserErrors.NotFoundByEmail);
            }

            existingUser.AddRole(UserRole.Customer);
            await context.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }

        var customer = new User(
            normalizedEmail,
            command.FirstName,
            command.LastName,
            passwordHasher.Hash(command.Password),
            UserRole.Customer, emailVerified: false);
        context.Users.Add(customer);
        await context.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }
}
