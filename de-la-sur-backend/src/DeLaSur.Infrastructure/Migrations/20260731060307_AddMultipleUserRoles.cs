using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeLaSur.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AddMultipleUserRoles : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "UserRole",
            schema: "dbo",
            columns: table => new
            {
                Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                UserId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserRole", x => new { x.UserId, x.Role });
                table.ForeignKey(
                    name: "FK_UserRole_User_UserId",
                    column: x => x.UserId,
                    principalSchema: "dbo",
                    principalTable: "User",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.Sql("INSERT INTO dbo.UserRole (UserId, Role) SELECT Id, Role FROM dbo.[User]");

        migrationBuilder.DropColumn(
            name: "Role",
            schema: "dbo",
            table: "User");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Role",
            schema: "dbo",
            table: "User",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "Customer");

        migrationBuilder.Sql("""
            UPDATE users
            SET Role = COALESCE(
                (SELECT TOP 1 roles.Role
                 FROM dbo.UserRole roles
                 WHERE roles.UserId = users.Id
                 ORDER BY CASE roles.Role WHEN 'Admin' THEN 1 WHEN 'Operator' THEN 2 ELSE 3 END),
                'Customer')
            FROM dbo.[User] users
            """);

        migrationBuilder.DropTable(
            name: "UserRole",
            schema: "dbo");
    }
}