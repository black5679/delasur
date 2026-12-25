using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
#pragma warning disable IDE0161

namespace DeLaSur.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddVaultManagementConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM [dbo].[Vault] WHERE LEN([Name]) > 100)
                    THROW 50001, 'Vault names longer than 100 characters must be corrected before applying this migration.', 1;
                IF EXISTS (SELECT [Name] FROM [dbo].[Vault] GROUP BY [Name] HAVING COUNT(*) > 1)
                    THROW 50002, 'Duplicate vault names must be corrected before applying this migration.', 1;
                """);
            migrationBuilder.DropForeignKey(
                name: "FK_ItemStock_Vault_VaultId",
                schema: "dbo",
                table: "ItemStock");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "dbo",
                table: "Vault",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Vault_Name",
                schema: "dbo",
                table: "Vault",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStock_Vault_VaultId",
                schema: "dbo",
                table: "ItemStock",
                column: "VaultId",
                principalSchema: "dbo",
                principalTable: "Vault",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ItemStock_Vault_VaultId",
                schema: "dbo",
                table: "ItemStock");

            migrationBuilder.DropIndex(
                name: "IX_Vault_Name",
                schema: "dbo",
                table: "Vault");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "dbo",
                table: "Vault",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemStock_Vault_VaultId",
                schema: "dbo",
                table: "ItemStock",
                column: "VaultId",
                principalSchema: "dbo",
                principalTable: "Vault",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
