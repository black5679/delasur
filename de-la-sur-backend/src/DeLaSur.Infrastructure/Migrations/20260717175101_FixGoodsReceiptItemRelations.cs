using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeLaSur.Infrastructure.Migrations;

    /// <inheritdoc />
    public partial class FixGoodsReceiptItemRelations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseItem_GoodsReceipt_GoodsReceiptId",
                schema: "dbo",
                table: "PurchaseItem");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseItem_Purchase_PurchaseId1",
                schema: "dbo",
                table: "PurchaseItem");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseItem_GoodsReceiptId",
                schema: "dbo",
                table: "PurchaseItem");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseItem_PurchaseId1",
                schema: "dbo",
                table: "PurchaseItem");

            migrationBuilder.DropColumn(
                name: "GoodsReceiptId",
                schema: "dbo",
                table: "PurchaseItem");

            migrationBuilder.DropColumn(
                name: "PurchaseId1",
                schema: "dbo",
                table: "PurchaseItem");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GoodsReceiptId",
                schema: "dbo",
                table: "PurchaseItem",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PurchaseId1",
                schema: "dbo",
                table: "PurchaseItem",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseItem_GoodsReceiptId",
                schema: "dbo",
                table: "PurchaseItem",
                column: "GoodsReceiptId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseItem_PurchaseId1",
                schema: "dbo",
                table: "PurchaseItem",
                column: "PurchaseId1");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseItem_GoodsReceipt_GoodsReceiptId",
                schema: "dbo",
                table: "PurchaseItem",
                column: "GoodsReceiptId",
                principalSchema: "dbo",
                principalTable: "GoodsReceipt",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseItem_Purchase_PurchaseId1",
                schema: "dbo",
                table: "PurchaseItem",
                column: "PurchaseId1",
                principalSchema: "dbo",
                principalTable: "Purchase",
                principalColumn: "Id");
        }
    }
