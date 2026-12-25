using DeLaSur.SharedKernel;

namespace DeLaSur.Domain.Users;

public sealed class User : Entity
{
    public string Email { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string PasswordHash { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime? EmailVerifiedAt { get; private set; }
    public string? AccountTokenHash { get; private set; }
    public string? AccountTokenPurpose { get; private set; }
    public DateTime? AccountTokenExpiresAt { get; private set; }
    public string? RefreshTokenHash { get; private set; }
    public DateTime? RefreshTokenExpiresAt { get; private set; }
    public ICollection<UserRoleAssignment> Roles { get; private set; } = new List<UserRoleAssignment>();

    private User() { }

    public User(string email, string firstName, string lastName, string passwordHash, UserRole role, bool emailVerified = true)
    {
        Email = email.Trim();
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        PasswordHash = passwordHash;
        IsActive = true;
        EmailVerifiedAt = emailVerified ? DateTime.UtcNow : null;
        AddRole(role);
    }

    public void SetAccountToken(string tokenHash, string purpose, DateTime expiresAt)
    {
        AccountTokenHash = tokenHash;
        AccountTokenPurpose = purpose;
        AccountTokenExpiresAt = expiresAt;
    }

    public bool HasValidAccountToken(string tokenHash, string purpose, DateTime now) =>
        AccountTokenHash == tokenHash && AccountTokenPurpose == purpose && AccountTokenExpiresAt > now;

    public void VerifyEmail()
    {
        EmailVerifiedAt = DateTime.UtcNow;
        ClearAccountToken();
    }

    public void ResetPassword(string passwordHash)
    {
        PasswordHash = passwordHash;
        ClearAccountToken();
    }

    private void ClearAccountToken()
    {
        AccountTokenHash = null;
        AccountTokenPurpose = null;
        AccountTokenExpiresAt = null;
    }

    public void SetRefreshToken(string tokenHash, DateTime expiresAt)
    {
        RefreshTokenHash = tokenHash;
        RefreshTokenExpiresAt = expiresAt;
    }

    public bool HasValidRefreshToken(string tokenHash, DateTime now) =>
        IsActive && RefreshTokenHash == tokenHash && RefreshTokenExpiresAt > now;

    public void RevokeRefreshToken()
    {
        RefreshTokenHash = null;
        RefreshTokenExpiresAt = null;
    }

    public bool HasRole(UserRole role) => Roles.Any(assignment => assignment.Role == role);

    public void AddRole(UserRole role)
    {
        if (!HasRole(role))
        {
            Roles.Add(new UserRoleAssignment(role));
        }
    }

    public void SetRoles(IEnumerable<UserRole> roles)
    {
        UserRole[] distinctRoles = roles.Distinct().ToArray();
        if (distinctRoles.Length == 0)
        {
            throw new ArgumentException("At least one role is required.", nameof(roles));
        }

        Roles.Clear();
        foreach (UserRole role in distinctRoles)
        {
            AddRole(role);
        }
    }

    public void Update(string email, string firstName, string lastName, bool isActive, string? passwordHash)
    {
        Email = email.Trim();
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        IsActive = isActive;
        if (!string.IsNullOrWhiteSpace(passwordHash))
        {
            PasswordHash = passwordHash;
        }
    }
}
