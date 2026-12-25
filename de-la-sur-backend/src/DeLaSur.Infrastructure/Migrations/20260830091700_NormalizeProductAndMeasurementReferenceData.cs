using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional
#pragma warning disable CA1861 // Generated migration metadata arrays
#pragma warning disable IDE0161 // Keep generated namespace style

namespace DeLaSur.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeProductAndMeasurementReferenceData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Purchase_PurchaseStatus_Status",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropIndex(
                name: "IX_Purchase_Status",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.AddColumn<int>(
                name: "MeasurementUnitId",
                schema: "dbo",
                table: "PurchaseItem",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "StatusId",
                schema: "dbo",
                table: "Purchase",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<int>(
                name: "MeasurementUnitId",
                schema: "dbo",
                table: "GoodsReceiptItem",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.Sql("""
                UPDATE dbo.Purchase
                SET StatusId = CASE Status
                    WHEN 'Pending' THEN 1 WHEN 'Confirmed' THEN 2
                    WHEN 'Received' THEN 3 WHEN 'Cancelled' THEN 4 ELSE 1 END;
                """);

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.CreateTable(
                name: "GemConfigurationType",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GemConfigurationType", x => x.Id);
                    table.UniqueConstraint("AK_GemConfigurationType_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "MaterialPosition",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialPosition", x => x.Id);
                    table.UniqueConstraint("AK_MaterialPosition_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "MaterialShape",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialShape", x => x.Id);
                    table.UniqueConstraint("AK_MaterialShape_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "MaterialType",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MaterialType", x => x.Id);
                    table.UniqueConstraint("AK_MaterialType_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "MeasurementUnit",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Symbol = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MeasurementUnit", x => x.Id);
                    table.UniqueConstraint("AK_MeasurementUnit_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "ProductCollection",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCollection", x => x.Id);
                    table.UniqueConstraint("AK_ProductCollection_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "ProductSubtype",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductTypeId = table.Column<int>(type: "int", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductSubtype", x => x.Id);
                    table.UniqueConstraint("AK_ProductSubtype_Code", x => x.Code);
                    table.ForeignKey(
                        name: "FK_ProductSubtype_ProductType_ProductTypeId",
                        column: x => x.ProductTypeId,
                        principalSchema: "dbo",
                        principalTable: "ProductType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "WeightUnit",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WeightUnit", x => x.Id);
                    table.UniqueConstraint("AK_WeightUnit_Code", x => x.Code);
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "GemConfigurationType",
                columns: new[] { "Id", "Code", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "None", true, "Sin gemas", 1 },
                    { 2, "Center", true, "Gema central", 2 },
                    { 3, "Sides", true, "Gemas laterales", 3 },
                    { 4, "CenterAndSides", true, "Central y laterales", 4 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MaterialPosition",
                columns: new[] { "Id", "Code", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Centro", true, "Centro", 1 },
                    { 2, "Lateral", true, "Lateral", 2 },
                    { 3, "Estructura", true, "Estructura", 3 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MaterialShape",
                columns: new[] { "Id", "Code", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Redonda", true, "Redonda", 1 },
                    { 2, "Ovalada", true, "Ovalada", 2 },
                    { 3, "Princesa", true, "Princesa", 3 },
                    { 4, "Esmeralda", true, "Esmeralda", 4 },
                    { 5, "Pera", true, "Pera", 5 },
                    { 6, "Marquesa", true, "Marquesa", 6 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MaterialType",
                columns: new[] { "Id", "Code", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Gem", true, "Gema", 1 },
                    { 2, "Metal", true, "Metal", 2 }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "MeasurementUnit",
                columns: new[] { "Id", "Code", "IsActive", "Name", "SortOrder", "Symbol" },
                values: new object[,]
                {
                    { 1, "MM", true, "Milímetro", 1, "mm" },
                    { 2, "CM", true, "Centímetro", 2, "cm" }
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "WeightUnit",
                columns: new[] { "Id", "Code", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Gram", true, "Gramo", 1 },
                    { 2, "Carat", true, "Quilate", 2 }
                });

            migrationBuilder.Sql("""
                INSERT INTO dbo.GemConfigurationType (Code, Name, SortOrder, IsActive)
                VALUES ('Custom', N'Personalizada', 5, 1);

                INSERT INTO dbo.ProductSubtype (ProductTypeId, Code, Name, SortOrder, IsActive)
                SELECT 1, v.Code, v.Name, v.SortOrder, 1
                FROM (VALUES
                    (N'Solitario', N'Solitario', 1), (N'Halo', N'Halo', 2),
                    (N'Tres piedras', N'Tres piedras', 3), (N'Alianza', N'Alianza', 4),
                    (N'Eternidad', N'Eternidad', 5), (N'Personalizado', N'Personalizado', 6)
                ) v(Code, Name, SortOrder)
                WHERE EXISTS (SELECT 1 FROM dbo.ProductType pt WHERE pt.Id = 1)
                  AND NOT EXISTS (SELECT 1 FROM dbo.ProductSubtype ps WHERE ps.Code = v.Code);

                INSERT INTO dbo.ProductCollection (Code, Name, SortOrder, IsActive)
                SELECT DISTINCT p.Collection, p.Collection, 100, 1 FROM dbo.Product p
                WHERE p.Collection IS NOT NULL AND NOT EXISTS
                    (SELECT 1 FROM dbo.ProductCollection c WHERE c.Code = p.Collection);

                INSERT INTO dbo.ProductSubtype (ProductTypeId, Code, Name, SortOrder, IsActive)
                SELECT MIN(p.ProductTypeId), p.Subtype, p.Subtype, 100, 1 FROM dbo.Product p
                WHERE p.Subtype IS NOT NULL AND NOT EXISTS
                    (SELECT 1 FROM dbo.ProductSubtype s WHERE s.Code = p.Subtype)
                GROUP BY p.Subtype;

                INSERT INTO dbo.GemConfigurationType (Code, Name, SortOrder, IsActive)
                SELECT DISTINCT p.GemConfiguration, p.GemConfiguration, 100, 1 FROM dbo.Product p
                WHERE p.GemConfiguration IS NOT NULL AND NOT EXISTS
                    (SELECT 1 FROM dbo.GemConfigurationType g WHERE g.Code = p.GemConfiguration);

                INSERT INTO dbo.WeightUnit (Code, Name, SortOrder, IsActive)
                SELECT DISTINCT pm.WeightUnit, pm.WeightUnit, 100, 1 FROM dbo.ProductMaterial pm
                WHERE NOT EXISTS (SELECT 1 FROM dbo.WeightUnit u WHERE u.Code = pm.WeightUnit);

                INSERT INTO dbo.MaterialShape (Code, Name, SortOrder, IsActive)
                SELECT DISTINCT pm.Shape, pm.Shape, 100, 1 FROM dbo.ProductMaterial pm
                WHERE pm.Shape IS NOT NULL AND NOT EXISTS
                    (SELECT 1 FROM dbo.MaterialShape s WHERE s.Code = pm.Shape);

                INSERT INTO dbo.MaterialPosition (Code, Name, SortOrder, IsActive)
                SELECT DISTINCT pm.Position, pm.Position, 100, 1 FROM dbo.ProductMaterial pm
                WHERE pm.Position IS NOT NULL AND NOT EXISTS
                    (SELECT 1 FROM dbo.MaterialPosition p WHERE p.Code = pm.Position);

                INSERT INTO dbo.MaterialType (Code, Name, SortOrder, IsActive)
                SELECT DISTINCT st.MaterialType, st.MaterialType, 100, 1 FROM dbo.SlotType st
                WHERE NOT EXISTS (SELECT 1 FROM dbo.MaterialType mt WHERE mt.Code = st.MaterialType);
                """);

            migrationBuilder.CreateIndex(
                name: "IX_SlotType_MaterialType",
                schema: "dbo",
                table: "SlotType",
                column: "MaterialType");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseItem_MeasurementUnitId",
                schema: "dbo",
                table: "PurchaseItem",
                column: "MeasurementUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Purchase_StatusId",
                schema: "dbo",
                table: "Purchase",
                column: "StatusId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductMaterial_Position",
                schema: "dbo",
                table: "ProductMaterial",
                column: "Position");

            migrationBuilder.CreateIndex(
                name: "IX_ProductMaterial_Shape",
                schema: "dbo",
                table: "ProductMaterial",
                column: "Shape");

            migrationBuilder.CreateIndex(
                name: "IX_ProductMaterial_WeightUnit",
                schema: "dbo",
                table: "ProductMaterial",
                column: "WeightUnit");

            migrationBuilder.CreateIndex(
                name: "IX_Product_Collection",
                schema: "dbo",
                table: "Product",
                column: "Collection");

            migrationBuilder.CreateIndex(
                name: "IX_Product_GemConfiguration",
                schema: "dbo",
                table: "Product",
                column: "GemConfiguration");

            migrationBuilder.CreateIndex(
                name: "IX_Product_Subtype",
                schema: "dbo",
                table: "Product",
                column: "Subtype");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceiptItem_MeasurementUnitId",
                schema: "dbo",
                table: "GoodsReceiptItem",
                column: "MeasurementUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductSubtype_ProductTypeId",
                schema: "dbo",
                table: "ProductSubtype",
                column: "ProductTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsReceiptItem_MeasurementUnit_MeasurementUnitId",
                schema: "dbo",
                table: "GoodsReceiptItem",
                column: "MeasurementUnitId",
                principalSchema: "dbo",
                principalTable: "MeasurementUnit",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_GemConfigurationType_GemConfiguration",
                schema: "dbo",
                table: "Product",
                column: "GemConfiguration",
                principalSchema: "dbo",
                principalTable: "GemConfigurationType",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_ProductCollection_Collection",
                schema: "dbo",
                table: "Product",
                column: "Collection",
                principalSchema: "dbo",
                principalTable: "ProductCollection",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Product_ProductSubtype_Subtype",
                schema: "dbo",
                table: "Product",
                column: "Subtype",
                principalSchema: "dbo",
                principalTable: "ProductSubtype",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductMaterial_MaterialPosition_Position",
                schema: "dbo",
                table: "ProductMaterial",
                column: "Position",
                principalSchema: "dbo",
                principalTable: "MaterialPosition",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductMaterial_MaterialShape_Shape",
                schema: "dbo",
                table: "ProductMaterial",
                column: "Shape",
                principalSchema: "dbo",
                principalTable: "MaterialShape",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductMaterial_WeightUnit_WeightUnit",
                schema: "dbo",
                table: "ProductMaterial",
                column: "WeightUnit",
                principalSchema: "dbo",
                principalTable: "WeightUnit",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchase_PurchaseStatus_StatusId",
                schema: "dbo",
                table: "Purchase",
                column: "StatusId",
                principalSchema: "dbo",
                principalTable: "PurchaseStatus",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseItem_MeasurementUnit_MeasurementUnitId",
                schema: "dbo",
                table: "PurchaseItem",
                column: "MeasurementUnitId",
                principalSchema: "dbo",
                principalTable: "MeasurementUnit",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SlotType_MaterialType_MaterialType",
                schema: "dbo",
                table: "SlotType",
                column: "MaterialType",
                principalSchema: "dbo",
                principalTable: "MaterialType",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GoodsReceiptItem_MeasurementUnit_MeasurementUnitId",
                schema: "dbo",
                table: "GoodsReceiptItem");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_GemConfigurationType_GemConfiguration",
                schema: "dbo",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_ProductCollection_Collection",
                schema: "dbo",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_Product_ProductSubtype_Subtype",
                schema: "dbo",
                table: "Product");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductMaterial_MaterialPosition_Position",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductMaterial_MaterialShape_Shape",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductMaterial_WeightUnit_WeightUnit",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchase_PurchaseStatus_StatusId",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseItem_MeasurementUnit_MeasurementUnitId",
                schema: "dbo",
                table: "PurchaseItem");

            migrationBuilder.DropForeignKey(
                name: "FK_SlotType_MaterialType_MaterialType",
                schema: "dbo",
                table: "SlotType");

            migrationBuilder.DropTable(
                name: "GemConfigurationType",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MaterialPosition",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MaterialShape",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MaterialType",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "MeasurementUnit",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ProductCollection",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "ProductSubtype",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "WeightUnit",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_SlotType_MaterialType",
                schema: "dbo",
                table: "SlotType");

            migrationBuilder.DropIndex(
                name: "IX_PurchaseItem_MeasurementUnitId",
                schema: "dbo",
                table: "PurchaseItem");

            migrationBuilder.DropIndex(
                name: "IX_Purchase_StatusId",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropIndex(
                name: "IX_ProductMaterial_Position",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropIndex(
                name: "IX_ProductMaterial_Shape",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropIndex(
                name: "IX_ProductMaterial_WeightUnit",
                schema: "dbo",
                table: "ProductMaterial");

            migrationBuilder.DropIndex(
                name: "IX_Product_Collection",
                schema: "dbo",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Product_GemConfiguration",
                schema: "dbo",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_Product_Subtype",
                schema: "dbo",
                table: "Product");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceiptItem_MeasurementUnitId",
                schema: "dbo",
                table: "GoodsReceiptItem");

            migrationBuilder.DropColumn(
                name: "MeasurementUnitId",
                schema: "dbo",
                table: "PurchaseItem");

            migrationBuilder.DropColumn(
                name: "MeasurementUnitId",
                schema: "dbo",
                table: "GoodsReceiptItem");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "dbo",
                table: "Purchase",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE dbo.Purchase
                SET Status = CASE StatusId
                    WHEN 1 THEN 'Pending' WHEN 2 THEN 'Confirmed'
                    WHEN 3 THEN 'Received' WHEN 4 THEN 'Cancelled' ELSE 'Pending' END;
                """);

            migrationBuilder.DropColumn(
                name: "StatusId",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.CreateIndex(
                name: "IX_Purchase_Status",
                schema: "dbo",
                table: "Purchase",
                column: "Status");

            migrationBuilder.AddForeignKey(
                name: "FK_Purchase_PurchaseStatus_Status",
                schema: "dbo",
                table: "Purchase",
                column: "Status",
                principalSchema: "dbo",
                principalTable: "PurchaseStatus",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
