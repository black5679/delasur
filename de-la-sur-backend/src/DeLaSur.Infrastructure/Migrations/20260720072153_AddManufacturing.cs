using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
#pragma warning disable IDE0161, CA1861

namespace DeLaSur.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddManufacturing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ManufacturingOrder",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    DestinationVaultId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ConfirmedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManufacturingOrder", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ManufacturingOrder_Product_ProductId",
                        column: x => x.ProductId,
                        principalSchema: "dbo",
                        principalTable: "Product",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ManufacturingOrder_Vault_DestinationVaultId",
                        column: x => x.DestinationVaultId,
                        principalSchema: "dbo",
                        principalTable: "Vault",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ManufacturingMaterial",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ManufacturingOrderId = table.Column<int>(type: "int", nullable: false),
                    ItemStockId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ManufacturingMaterial", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ManufacturingMaterial_ItemStock_ItemStockId",
                        column: x => x.ItemStockId,
                        principalSchema: "dbo",
                        principalTable: "ItemStock",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ManufacturingMaterial_ManufacturingOrder_ManufacturingOrderId",
                        column: x => x.ManufacturingOrderId,
                        principalSchema: "dbo",
                        principalTable: "ManufacturingOrder",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingMaterial_ItemStockId",
                schema: "dbo",
                table: "ManufacturingMaterial",
                column: "ItemStockId");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingMaterial_ManufacturingOrderId_ItemStockId",
                schema: "dbo",
                table: "ManufacturingMaterial",
                columns: new[] { "ManufacturingOrderId", "ItemStockId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrder_DestinationVaultId",
                schema: "dbo",
                table: "ManufacturingOrder",
                column: "DestinationVaultId");

            migrationBuilder.CreateIndex(
                name: "IX_ManufacturingOrder_ProductId",
                schema: "dbo",
                table: "ManufacturingOrder",
                column: "ProductId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ManufacturingMaterial",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ManufacturingOrder",
                schema: "dbo");
        }
    }
}
