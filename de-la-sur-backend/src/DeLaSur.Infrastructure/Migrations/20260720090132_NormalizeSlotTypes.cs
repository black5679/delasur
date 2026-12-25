using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
#pragma warning disable IDE0161, CA1861

namespace DeLaSur.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeSlotTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SlotTypeId",
                schema: "dbo",
                table: "ProductMaterial",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "ProductType",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductType", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SlotType",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MaterialType = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SlotType", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SlotType_ProductType_ProductTypeId",
                        column: x => x.ProductTypeId,
                        principalSchema: "dbo",
                        principalTable: "ProductType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.Sql(
                """
                SET IDENTITY_INSERT [dbo].[ProductType] ON;
                INSERT INTO [dbo].[ProductType]
                    ([Id], [Code], [Name], [CreatedAt], [IsActive])
                VALUES
                    (1, N'GENERAL', N'General', SYSUTCDATETIME(), 1);
                SET IDENTITY_INSERT [dbo].[ProductType] OFF;

                SET IDENTITY_INSERT [dbo].[SlotType] ON;
                INSERT INTO [dbo].[SlotType]
                    ([Id], [ProductTypeId], [Code], [Name], [MaterialType], [CreatedAt], [IsActive])
                VALUES
                    (1, 1, N'CENTER_GEM', N'Gema central', N'Gem', SYSUTCDATETIME(), 1),
                    (2, 1, N'SIDE_GEMS', N'Gemas laterales', N'Gem', SYSUTCDATETIME(), 1),
                    (3, 1, N'METAL', N'Metal', N'Metal', SYSUTCDATETIME(), 1);
                SET IDENTITY_INSERT [dbo].[SlotType] OFF;

                UPDATE [dbo].[ProductMaterial]
                SET [SlotTypeId] =
                    CASE [Slot]
                        WHEN N'CenterGem' THEN 1
                        WHEN N'Metal' THEN 3
                        ELSE 2
                    END;
                """);

            migrationBuilder.DropColumn(
                name: "Slot",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.CreateIndex(
                name: "IX_ProductMaterial_SlotTypeId",
                schema: "dbo",
                table: "ProductMaterial",
                column: "SlotTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductType_Code",
                schema: "dbo",
                table: "ProductType",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SlotType_ProductTypeId_Code",
                schema: "dbo",
                table: "SlotType",
                columns: new[] { "ProductTypeId", "Code" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductMaterial_SlotType_SlotTypeId",
                schema: "dbo",
                table: "ProductMaterial",
                column: "SlotTypeId",
                principalSchema: "dbo",
                principalTable: "SlotType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductMaterial_SlotType_SlotTypeId",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropTable(
                name: "SlotType",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ProductType",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_ProductMaterial_SlotTypeId",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropColumn(
                name: "SlotTypeId",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.AddColumn<string>(
                name: "Slot",
                schema: "dbo",
                table: "ProductMaterial",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");
        }
    }
}
