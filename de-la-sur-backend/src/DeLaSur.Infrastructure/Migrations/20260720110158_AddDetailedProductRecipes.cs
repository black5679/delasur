using Microsoft.EntityFrameworkCore.Migrations;

#pragma warning disable CA1861
#pragma warning disable IDE0161

#nullable disable

namespace DeLaSur.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddDetailedProductRecipes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductMaterial_ProductId_ItemId",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.AddColumn<decimal>(
                name: "EstimatedWeight",
                schema: "dbo",
                table: "ProductMaterial",
                type: "decimal(12,3)",
                precision: 12,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsRequired",
                schema: "dbo",
                table: "ProductMaterial",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "Length",
                schema: "dbo",
                table: "ProductMaterial",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Position",
                schema: "dbo",
                table: "ProductMaterial",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Shape",
                schema: "dbo",
                table: "ProductMaterial",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SlotName",
                schema: "dbo",
                table: "ProductMaterial",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "WastePercentage",
                schema: "dbo",
                table: "ProductMaterial",
                type: "decimal(5,2)",
                precision: 5,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "WeightUnit",
                schema: "dbo",
                table: "ProductMaterial",
                type: "nvarchar(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Width",
                schema: "dbo",
                table: "ProductMaterial",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Collection",
                schema: "dbo",
                table: "Product",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GemConfiguration",
                schema: "dbo",
                table: "Product",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Sku",
                schema: "dbo",
                table: "Product",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Subtype",
                schema: "dbo",
                table: "Product",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE [dbo].[Product]
                SET [Sku] = CONCAT('PROD-', RIGHT(CONCAT('000000', [Id]), 6)),
                    [GemConfiguration] = 'Custom',
                    [Subtype] = CASE WHEN [ProductTypeId] = 1 THEN 'Personalizado' ELSE NULL END;

                UPDATE [material]
                SET [SlotName] = [slot].[Name],
                    [EstimatedWeight] = CASE WHEN [slot].[MaterialType] = 'Metal' THEN 1 ELSE 0.1 END,
                    [WeightUnit] = CASE WHEN [slot].[MaterialType] = 'Metal' THEN 'Gram' ELSE 'Carat' END,
                    [WastePercentage] = CASE WHEN [slot].[MaterialType] = 'Metal' THEN 5 ELSE 0 END,
                    [IsRequired] = 1
                FROM [dbo].[ProductMaterial] AS [material]
                INNER JOIN [dbo].[SlotType] AS [slot] ON [slot].[Id] = [material].[SlotTypeId];
                """);

            migrationBuilder.CreateIndex(
                name: "IX_ProductMaterial_ProductId_ItemId",
                schema: "dbo",
                table: "ProductMaterial",
                columns: new[] { "ProductId", "ItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_Product_Sku",
                schema: "dbo",
                table: "Product",
                column: "Sku",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ProductMaterial_ProductId_ItemId",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropIndex(
                name: "IX_Product_Sku",
                schema: "dbo",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "EstimatedWeight",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropColumn(
                name: "IsRequired",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropColumn(
                name: "Length",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropColumn(
                name: "Position",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropColumn(
                name: "Shape",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropColumn(
                name: "SlotName",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropColumn(
                name: "WastePercentage",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropColumn(
                name: "WeightUnit",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropColumn(
                name: "Width",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropColumn(
                name: "Collection",
                schema: "dbo",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "GemConfiguration",
                schema: "dbo",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "Sku",
                schema: "dbo",
                table: "Product");

            migrationBuilder.DropColumn(
                name: "Subtype",
                schema: "dbo",
                table: "Product");

            migrationBuilder.CreateIndex(
                name: "IX_ProductMaterial_ProductId_ItemId",
                schema: "dbo",
                table: "ProductMaterial",
                columns: new[] { "ProductId", "ItemId" },
                unique: true);
        }
    }
}
