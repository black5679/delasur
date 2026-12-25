using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeLaSur.Infrastructure.Migrations;

    /// <inheritdoc />
    public partial class AddStoreAccountRecovery : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "AccountTokenExpiresAt",
                schema: "dbo",
                table: "User",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AccountTokenHash",
                schema: "dbo",
                table: "User",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AccountTokenPurpose",
                schema: "dbo",
                table: "User",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "EmailVerifiedAt",
                schema: "dbo",
                table: "User",
                type: "datetime2",
                nullable: true);

            migrationBuilder.Sql("UPDATE [dbo].[User] SET [EmailVerifiedAt] = SYSUTCDATETIME() WHERE [IsActive] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountTokenExpiresAt",
                schema: "dbo",
                table: "User");

            migrationBuilder.DropColumn(
                name: "AccountTokenHash",
                schema: "dbo",
                table: "User");

            migrationBuilder.DropColumn(
                name: "AccountTokenPurpose",
                schema: "dbo",
                table: "User");

            migrationBuilder.DropColumn(
                name: "EmailVerifiedAt",
                schema: "dbo",
                table: "User");
        }
    }
