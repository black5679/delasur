using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeLaSur.Infrastructure.Migrations;

    /// <inheritdoc />
    public partial class AddUserRoles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Role",
                schema: "dbo",
                table: "User",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Operator");

            migrationBuilder.Sql("""
                UPDATE [dbo].[User]
                SET [Role] = 'Admin'
                WHERE [Id] = (SELECT MIN([Id]) FROM [dbo].[User]);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Role",
                schema: "dbo",
                table: "User");
        }
    }
