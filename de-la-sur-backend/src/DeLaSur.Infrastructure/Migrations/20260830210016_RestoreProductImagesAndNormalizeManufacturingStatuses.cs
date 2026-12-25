using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional
#pragma warning disable CA1861 // Generated migration metadata uses constant arrays.

namespace DeLaSur.Infrastructure.Migrations;

/// <inheritdoc />
public partial class RestoreProductImagesAndNormalizeManufacturingStatuses : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<int>(
            name: "StatusId",
            schema: "dbo",
            table: "ManufacturingOrder",
            type: "int",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "ManufacturingStatusDefinition",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ManufacturingStatusDefinition", x => x.Id);
                table.UniqueConstraint("AK_ManufacturingStatusDefinition_Code", x => x.Code);
            });

        migrationBuilder.CreateTable(
            name: "ProductImage",
            schema: "dbo",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ProductId = table.Column<int>(type: "int", nullable: false),
                FileName = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                ContentType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Data = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                SortOrder = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ProductImage", x => x.Id);
                table.ForeignKey(
                    name: "FK_ProductImage_Product_ProductId",
                    column: x => x.ProductId,
                    principalSchema: "dbo",
                    principalTable: "Product",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            schema: "dbo",
            table: "ManufacturingStatusDefinition",
            columns: new[] { "Id", "Code", "IsActive", "Name", "SortOrder" },
            values: new object[,]
            {
                { 1, "Pending", true, "Pendiente", 1 },
                { 2, "Confirmed", true, "Confirmada", 2 },
                { 3, "Cancelled", true, "Cancelada", 3 }
            });

        migrationBuilder.Sql(
            """
            UPDATE [dbo].[ManufacturingOrder]
            SET [StatusId] = CASE [Status]
                WHEN N'Confirmed' THEN 2
                WHEN N'Cancelled' THEN 3
                ELSE 1
            END;
            """);

        migrationBuilder.DropColumn(
            name: "Status",
            schema: "dbo",
            table: "ManufacturingOrder");

        migrationBuilder.AlterColumn<int>(
            name: "StatusId",
            schema: "dbo",
            table: "ManufacturingOrder",
            type: "int",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int",
            oldNullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_ManufacturingOrder_StatusId",
            schema: "dbo",
            table: "ManufacturingOrder",
            column: "StatusId");

        migrationBuilder.CreateIndex(
            name: "IX_ProductImage_ProductId_SortOrder",
            schema: "dbo",
            table: "ProductImage",
            columns: new[] { "ProductId", "SortOrder" });

        migrationBuilder.AddForeignKey(
            name: "FK_ManufacturingOrder_ManufacturingStatusDefinition_StatusId",
            schema: "dbo",
            table: "ManufacturingOrder",
            column: "StatusId",
            principalSchema: "dbo",
            principalTable: "ManufacturingStatusDefinition",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_ManufacturingOrder_ManufacturingStatusDefinition_StatusId",
            schema: "dbo",
            table: "ManufacturingOrder");

        migrationBuilder.DropTable(
            name: "ManufacturingStatusDefinition",
            schema: "dbo");

        migrationBuilder.DropTable(
            name: "ProductImage",
            schema: "dbo");

        migrationBuilder.DropIndex(
            name: "IX_ManufacturingOrder_StatusId",
            schema: "dbo",
            table: "ManufacturingOrder");

        migrationBuilder.AddColumn<string>(
            name: "Status",
            schema: "dbo",
            table: "ManufacturingOrder",
            type: "nvarchar(20)",
            maxLength: 20,
            nullable: false,
            defaultValue: "Pending");

        migrationBuilder.Sql(
            """
            UPDATE [dbo].[ManufacturingOrder]
            SET [Status] = CASE [StatusId]
                WHEN 2 THEN N'Confirmed'
                WHEN 3 THEN N'Cancelled'
                ELSE N'Pending'
            END;
            """);

        migrationBuilder.DropColumn(
            name: "StatusId",
            schema: "dbo",
            table: "ManufacturingOrder");

    }
}
