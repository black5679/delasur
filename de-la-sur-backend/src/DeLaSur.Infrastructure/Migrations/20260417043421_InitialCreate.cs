using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeLaSur.Infrastructure.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "dbo");

        migrationBuilder.CreateTable(
            name: "Clarity",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clarity", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Color",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                ColorHex = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Color", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Cut",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cut", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "GemSubcategory",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                GemCategoryId = table.Column<int>(type: "int", nullable: false),
                Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GemSubcategory", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Item",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Item", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "MetalSubcategory",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MetalCategoryId = table.Column<int>(type: "int", nullable: false),
                Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_MetalSubcategory", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Purchase",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Purchase", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "User",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Email = table.Column<string>(type: "nvarchar(450)", nullable: false),
                FirstName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_User", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "VaultType",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VaultType", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Gem",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ItemId = table.Column<int>(type: "int", nullable: false),
                ClarityId = table.Column<int>(type: "int", nullable: false),
                ColorId = table.Column<int>(type: "int", nullable: false),
                CutId = table.Column<int>(type: "int", nullable: false),
                GemSubcategoryId = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Gem", x => x.Id);
                table.ForeignKey(
                    name: "FK_Gem_Clarity_ClarityId",
                    column: x => x.ClarityId,
                    principalSchema: "dbo",
                    principalTable: "Clarity",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Gem_Color_ColorId",
                    column: x => x.ColorId,
                    principalSchema: "dbo",
                    principalTable: "Color",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Gem_Cut_CutId",
                    column: x => x.CutId,
                    principalSchema: "dbo",
                    principalTable: "Cut",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Gem_GemSubcategory_GemSubcategoryId",
                    column: x => x.GemSubcategoryId,
                    principalSchema: "dbo",
                    principalTable: "GemSubcategory",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Gem_Item_ItemId",
                    column: x => x.ItemId,
                    principalSchema: "dbo",
                    principalTable: "Item",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Product",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ItemId = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Product", x => x.Id);
                table.ForeignKey(
                    name: "FK_Product_Item_ItemId",
                    column: x => x.ItemId,
                    principalSchema: "dbo",
                    principalTable: "Item",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Purity",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MetalSubcategoryId = table.Column<int>(type: "int", nullable: false),
                Code = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Purity", x => x.Id);
                table.ForeignKey(
                    name: "FK_Purity_MetalSubcategory_MetalSubcategoryId",
                    column: x => x.MetalSubcategoryId,
                    principalSchema: "dbo",
                    principalTable: "MetalSubcategory",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "GoodsReceipt",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PurchaseId = table.Column<int>(type: "int", nullable: false),
                PurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                Total = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GoodsReceipt", x => x.Id);
                table.ForeignKey(
                    name: "FK_GoodsReceipt_Purchase_PurchaseId",
                    column: x => x.PurchaseId,
                    principalSchema: "dbo",
                    principalTable: "Purchase",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Vault",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                VaultTypeId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Vault", x => x.Id);
                table.ForeignKey(
                    name: "FK_Vault_VaultType_VaultTypeId",
                    column: x => x.VaultTypeId,
                    principalSchema: "dbo",
                    principalTable: "VaultType",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Metal",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ItemId = table.Column<int>(type: "int", nullable: false),
                ColorId = table.Column<int>(type: "int", nullable: false),
                PurityId = table.Column<int>(type: "int", nullable: false),
                MetalSubcategoryId = table.Column<int>(type: "int", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Metal", x => x.Id);
                table.ForeignKey(
                    name: "FK_Metal_Color_ColorId",
                    column: x => x.ColorId,
                    principalSchema: "dbo",
                    principalTable: "Color",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Metal_Item_ItemId",
                    column: x => x.ItemId,
                    principalSchema: "dbo",
                    principalTable: "Item",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Metal_MetalSubcategory_MetalSubcategoryId",
                    column: x => x.MetalSubcategoryId,
                    principalSchema: "dbo",
                    principalTable: "MetalSubcategory",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Metal_Purity_PurityId",
                    column: x => x.PurityId,
                    principalSchema: "dbo",
                    principalTable: "Purity",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "GoodsReceiptItem",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                GoodsReceiptId = table.Column<int>(type: "int", nullable: false),
                ItemId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Length = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Width = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Height = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Carat = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_GoodsReceiptItem", x => x.Id);
                table.ForeignKey(
                    name: "FK_GoodsReceiptItem_GoodsReceipt_GoodsReceiptId",
                    column: x => x.GoodsReceiptId,
                    principalSchema: "dbo",
                    principalTable: "GoodsReceipt",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_GoodsReceiptItem_Item_ItemId",
                    column: x => x.ItemId,
                    principalSchema: "dbo",
                    principalTable: "Item",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "PurchaseItem",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PurchaseId = table.Column<int>(type: "int", nullable: false),
                ItemId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Length = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Width = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Height = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Carat = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Subtotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                GoodsReceiptId = table.Column<int>(type: "int", nullable: true),
                PurchaseId1 = table.Column<int>(type: "int", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_PurchaseItem", x => x.Id);
                table.ForeignKey(
                    name: "FK_PurchaseItem_GoodsReceipt_GoodsReceiptId",
                    column: x => x.GoodsReceiptId,
                    principalSchema: "dbo",
                    principalTable: "GoodsReceipt",
                    principalColumn: "Id");
                table.ForeignKey(
                    name: "FK_PurchaseItem_Item_ItemId",
                    column: x => x.ItemId,
                    principalSchema: "dbo",
                    principalTable: "Item",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PurchaseItem_Purchase_PurchaseId",
                    column: x => x.PurchaseId,
                    principalSchema: "dbo",
                    principalTable: "Purchase",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_PurchaseItem_Purchase_PurchaseId1",
                    column: x => x.PurchaseId1,
                    principalSchema: "dbo",
                    principalTable: "Purchase",
                    principalColumn: "Id");
            });

        migrationBuilder.CreateTable(
            name: "ItemStock",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ItemId = table.Column<int>(type: "int", nullable: false),
                VaultId = table.Column<int>(type: "int", nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Length = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                Width = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                Height = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                Carat = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                Stock = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ItemStock", x => x.Id);
                table.ForeignKey(
                    name: "FK_ItemStock_Item_ItemId",
                    column: x => x.ItemId,
                    principalSchema: "dbo",
                    principalTable: "Item",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ItemStock_Vault_VaultId",
                    column: x => x.VaultId,
                    principalSchema: "dbo",
                    principalTable: "Vault",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Gem_ClarityId",
            schema: "dbo",
            table: "Gem",
            column: "ClarityId");

        migrationBuilder.CreateIndex(
            name: "IX_Gem_ColorId",
            schema: "dbo",
            table: "Gem",
            column: "ColorId");

        migrationBuilder.CreateIndex(
            name: "IX_Gem_CutId",
            schema: "dbo",
            table: "Gem",
            column: "CutId");

        migrationBuilder.CreateIndex(
            name: "IX_Gem_GemSubcategoryId",
            schema: "dbo",
            table: "Gem",
            column: "GemSubcategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Gem_ItemId",
            schema: "dbo",
            table: "Gem",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_GoodsReceipt_PurchaseId",
            schema: "dbo",
            table: "GoodsReceipt",
            column: "PurchaseId");

        migrationBuilder.CreateIndex(
            name: "IX_GoodsReceiptItem_GoodsReceiptId",
            schema: "dbo",
            table: "GoodsReceiptItem",
            column: "GoodsReceiptId");

        migrationBuilder.CreateIndex(
            name: "IX_GoodsReceiptItem_ItemId",
            schema: "dbo",
            table: "GoodsReceiptItem",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_ItemStock_ItemId",
            schema: "dbo",
            table: "ItemStock",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_ItemStock_VaultId",
            schema: "dbo",
            table: "ItemStock",
            column: "VaultId");

        migrationBuilder.CreateIndex(
            name: "IX_Metal_ColorId",
            schema: "dbo",
            table: "Metal",
            column: "ColorId");

        migrationBuilder.CreateIndex(
            name: "IX_Metal_ItemId",
            schema: "dbo",
            table: "Metal",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_Metal_MetalSubcategoryId",
            schema: "dbo",
            table: "Metal",
            column: "MetalSubcategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_Metal_PurityId",
            schema: "dbo",
            table: "Metal",
            column: "PurityId");

        migrationBuilder.CreateIndex(
            name: "IX_Product_ItemId",
            schema: "dbo",
            table: "Product",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseItem_GoodsReceiptId",
            schema: "dbo",
            table: "PurchaseItem",
            column: "GoodsReceiptId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseItem_ItemId",
            schema: "dbo",
            table: "PurchaseItem",
            column: "ItemId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseItem_PurchaseId",
            schema: "dbo",
            table: "PurchaseItem",
            column: "PurchaseId");

        migrationBuilder.CreateIndex(
            name: "IX_PurchaseItem_PurchaseId1",
            schema: "dbo",
            table: "PurchaseItem",
            column: "PurchaseId1");

        migrationBuilder.CreateIndex(
            name: "IX_Purity_MetalSubcategoryId",
            schema: "dbo",
            table: "Purity",
            column: "MetalSubcategoryId");

        migrationBuilder.CreateIndex(
            name: "IX_User_Email",
            schema: "dbo",
            table: "User",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Vault_VaultTypeId",
            schema: "dbo",
            table: "Vault",
            column: "VaultTypeId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Gem",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "GoodsReceiptItem",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "ItemStock",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "Metal",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "Product",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "PurchaseItem",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "User",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "Clarity",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "Cut",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "GemSubcategory",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "Vault",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "Color",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "Purity",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "GoodsReceipt",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "Item",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "VaultType",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "MetalSubcategory",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "Purchase",
            schema: "dbo");
    }
}
