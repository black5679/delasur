using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeLaSur.Infrastructure.Migrations;

    /// <inheritdoc />
    public partial class AddItemStockBusinessKeyUniqueConstraint : Migration
    {
        private static readonly string[] ItemStockBusinessKeyColumns = ["ItemId", "VaultId", "Length", "Width", "Height", "Carat"];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ItemStock_ItemId",
                schema: "dbo",
                table: "ItemStock");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStock_ItemId_VaultId_Length_Width_Height_Carat",
                schema: "dbo",
                table: "ItemStock",
                columns: ItemStockBusinessKeyColumns,
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ItemStock_ItemId_VaultId_Length_Width_Height_Carat",
                schema: "dbo",
                table: "ItemStock");

            migrationBuilder.CreateIndex(
                name: "IX_ItemStock_ItemId",
                schema: "dbo",
                table: "ItemStock",
                column: "ItemId");
        }
    }
