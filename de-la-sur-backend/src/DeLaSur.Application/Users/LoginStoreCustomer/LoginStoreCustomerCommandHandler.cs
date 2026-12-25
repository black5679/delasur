using DeLaSur.Application.Abstractions.Authentication;
using DeLaSur.Application.Abstractions.Data;
using DeLaSur.Application.Abstractions.Messaging;
using DeLaSur.Domain.Users;
using DeLaSur.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace DeLaSur.Application.Users.Store;

internal sealed class LoginStoreCustomerCommandHandler(
    IApplicationDbContext context,
    IPasswordHasher passwordHasher,
    ITokenProvider tokenProvider) : ICommandHandler<LoginStoreCustomerCommand, string>
{
    public async Task<Result<string>> Handle(LoginStoreCustomerCommand command, CancellationToken cancellationToken)
    {
        string normalizedEmail = command.Email.Trim().ToUpperInvariant();
        User? customer = await context.Users.AsNoTracking()
            .Include(user => user.Roles)
            .SingleOrDefaultAsync(
                user => user.Email == normalizedEmail && user.Roles.Any(role => role.Role == UserRole.Customer) && user.IsActive,
                cancellationToken);
        if (customer is null || customer.EmailVerifiedAt is null || !passwordHasher.Verify(command.Password, customer.PasswordHash))
        {
            return Result.Failure<string>(UserErrors.NotFoundByEmail);
        }

        return tokenProvider.Create(customer);
    }
}
