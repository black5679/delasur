namespace DeLaSur.Domain.Users;

public sealed class UserRoleAssignment
{
    private UserRoleAssignment() { }

    internal UserRoleAssignment(UserRole role)
    {
        Role = role;
    }

    public UserRole Role { get; private set; }
    public User User { get; private set; } = null!;
}