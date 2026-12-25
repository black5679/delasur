using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
#pragma warning disable IDE0161

namespace DeLaSur.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProductTypeToProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                schema: "dbo",
                table: "Product",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.Sql(
                """
                UPDATE [dbo].[ProductType]
                SET [Code] = N'ANILLO', [Name] = N'Anillo'
                WHERE [Id] = 1;

                SET IDENTITY_INSERT [dbo].[ProductType] ON;
                INSERT INTO [dbo].[ProductType]
                    ([Id], [Code], [Name], [CreatedAt], [IsActive])
                VALUES
                    (2, N'ARETE', N'Arete', SYSUTCDATETIME(), 1),
                    (3, N'COLLAR', N'Collar', SYSUTCDATETIME(), 1),
                    (4, N'PULSERA', N'Pulsera', SYSUTCDATETIME(), 1),
                    (5, N'DIJE', N'Dije', SYSUTCDATETIME(), 1);
                SET IDENTITY_INSERT [dbo].[ProductType] OFF;

                SET IDENTITY_INSERT [dbo].[SlotType] ON;
                INSERT INTO [dbo].[SlotType]
                    ([Id], [ProductTypeId], [Code], [Name], [MaterialType], [CreatedAt], [IsActive])
                VALUES
                    (4, 2, N'CENTER_GEM', N'Gema central', N'Gem', SYSUTCDATETIME(), 1),
                    (5, 2, N'SIDE_GEMS', N'Gemas laterales', N'Gem', SYSUTCDATETIME(), 1),
                    (6, 2, N'METAL', N'Metal', N'Metal', SYSUTCDATETIME(), 1),
                    (7, 3, N'CENTER_GEM', N'Gema central', N'Gem', SYSUTCDATETIME(), 1),
                    (8, 3, N'METAL', N'Metal', N'Metal', SYSUTCDATETIME(), 1),
                    (9, 4, N'GEMS', N'Gemas', N'Gem', SYSUTCDATETIME(), 1),
                    (10, 4, N'METAL', N'Metal', N'Metal', SYSUTCDATETIME(), 1),
                    (11, 5, N'CENTER_GEM', N'Gema central', N'Gem', SYSUTCDATETIME(), 1),
                    (12, 5, N'METAL', N'Metal', N'Metal', SYSUTCDATETIME(), 1);
                SET IDENTITY_INSERT [dbo].[SlotType] OFF;

                UPDATE [product]
                SET [ProductTypeId] =
                    CASE
                        WHEN [item].[Name] LIKE N'Arete%' THEN 2
                        WHEN [item].[Name] LIKE N'Collar%' THEN 3
                        WHEN [item].[Name] LIKE N'Pulsera%' THEN 4
                        WHEN [item].[Name] LIKE N'Dije%' THEN 5
                        ELSE 1
                    END
                FROM [dbo].[Product] AS [product]
                INNER JOIN [dbo].[Item] AS [item] ON [item].[Id] = [product].[ItemId];

                UPDATE [material]
                SET [SlotTypeId] =
                    CASE [product].[ProductTypeId]
                        WHEN 2 THEN CASE [material].[SlotTypeId] WHEN 3 THEN 6 WHEN 2 THEN 5 ELSE 4 END
                        WHEN 3 THEN CASE [material].[SlotTypeId] WHEN 3 THEN 8 ELSE 7 END
                        WHEN 4 THEN CASE [material].[SlotTypeId] WHEN 3 THEN 10 ELSE 9 END
                        WHEN 5 THEN CASE [material].[SlotTypeId] WHEN 3 THEN 12 ELSE 11 END
                        ELSE [material].[SlotTypeId]
                    END
                FROM [dbo].[ProductMaterial] AS [material]
                INNER JOIN [dbo].[Product] AS [product] ON [product].[Id] = [material].[ProductId];
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Product_ProductTypeId",
                schema: "dbo",
                table: "Product",
                column: "ProductTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Product_ProductType_ProductTypeId",
                schema: "dbo",
                table: "Product",
                column: "ProductTypeId",
                principalSchema: "dbo",
                principalTable: "ProductType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Product_ProductType_ProductTypeId",
                schema: "dbo",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Product_ProductTypeId",
                schema: "dbo",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                schema: "dbo",
                table: "Product");
        }
    }
}
