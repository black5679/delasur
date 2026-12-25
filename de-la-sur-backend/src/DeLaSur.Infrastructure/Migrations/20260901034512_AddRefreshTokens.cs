using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeLaSur.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AddRefreshTokens : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
                name: "RefreshTokenExpiresAt",
                schema: "dbo",
                table: "User",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RefreshTokenHash",
                schema: "dbo",
                table: "User",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: true);

        migrationBuilder.CreateIndex(
                name: "IX_User_RefreshTokenHash",
                schema: "dbo",
                table: "User",
                column: "RefreshTokenHash",
                unique: true,
                filter: "[RefreshTokenHash] IS NOT NULL");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
                name: "IX_User_RefreshTokenHash",
                schema: "dbo",
                table: "User");

        migrationBuilder.DropColumn(
                name: "RefreshTokenExpiresAt",
                schema: "dbo",
                table: "User");

        migrationBuilder.DropColumn(
                name: "RefreshTokenHash",
                schema: "dbo",
                table: "User");
    }
}
