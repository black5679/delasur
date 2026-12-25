using DeLaSur.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeLaSur.Infrastructure.Configurations.Users;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasIndex(user => user.Email).IsUnique();
        builder.HasIndex(user => user.RefreshTokenHash).IsUnique().HasFilter("[RefreshTokenHash] IS NOT NULL");
        builder.Property(user => user.RefreshTokenHash).HasMaxLength(64);
        builder.HasMany(user => user.Roles)
            .WithOne(role => role.User)
            .HasForeignKey("UserId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}

internal sealed class UserRoleAssignmentConfiguration : IEntityTypeConfiguration<UserRoleAssignment>
{
    public void Configure(EntityTypeBuilder<UserRoleAssignment> builder)
    {
        builder.ToTable("UserRole");
        builder.HasKey("UserId", nameof(UserRoleAssignment.Role));
        builder.Property(role => role.Role).HasConversion<string>().HasMaxLength(20);
    }
}
