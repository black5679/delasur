using System;
using Microsoft.EntityFrameworkCore.Migrations;

#pragma warning disable IDE0161, CA1861

#nullable disable

namespace DeLaSur.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSuppliersAndPurchaseCommercialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Currency",
                schema: "dbo",
                table: "Purchase",
                type: "nvarchar(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Discount",
                schema: "dbo",
                table: "Purchase",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "DocumentNumber",
                schema: "dbo",
                table: "Purchase",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DocumentType",
                schema: "dbo",
                table: "Purchase",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                schema: "dbo",
                table: "Purchase",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ExchangeRate",
                schema: "dbo",
                table: "Purchase",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "ExpectedDeliveryDate",
                schema: "dbo",
                table: "Purchase",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                schema: "dbo",
                table: "Purchase",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "OtherCosts",
                schema: "dbo",
                table: "Purchase",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "PaymentTerm",
                schema: "dbo",
                table: "Purchase",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                schema: "dbo",
                table: "Purchase",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Subtotal",
                schema: "dbo",
                table: "Purchase",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "SupplierId",
                schema: "dbo",
                table: "Purchase",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Tax",
                schema: "dbo",
                table: "Purchase",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "Supplier",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DocumentType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DocumentNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ContactName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supplier", x => x.Id);
                });

            migrationBuilder.Sql("""
                SET IDENTITY_INSERT [dbo].[Supplier] ON;
                INSERT INTO [dbo].[Supplier] ([Id], [Name], [DocumentType], [DocumentNumber], [CreatedAt], [IsActive])
                VALUES (1, N'Proveedor histórico por asignar', N'OTRO', N'LEGACY', SYSUTCDATETIME(), 0);
                SET IDENTITY_INSERT [dbo].[Supplier] OFF;
                UPDATE [dbo].[Purchase]
                SET [SupplierId] = 1, [Currency] = N'PEN', [ExchangeRate] = 1, [PaymentTerm] = N'Cash',
                    [Status] = N'Confirmed', [DocumentType] = N'Otro', [DocumentNumber] = CONCAT(N'LEGACY-', [Id]),
                    [Subtotal] = [Total];
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Purchase_SupplierId",
                schema: "dbo",
                table: "Purchase",
                column: "SupplierId");

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_DocumentType_DocumentNumber",
                schema: "dbo",
                table: "Supplier",
                columns: new[] { "DocumentType", "DocumentNumber" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchase_Supplier_SupplierId",
                schema: "dbo",
                table: "Purchase",
                column: "SupplierId",
                principalSchema: "dbo",
                principalTable: "Supplier",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Purchase_Supplier_SupplierId",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropTable(
                name: "Supplier",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_Purchase_SupplierId",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropColumn(
                name: "Currency",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropColumn(
                name: "Discount",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropColumn(
                name: "DocumentNumber",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropColumn(
                name: "DocumentType",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropColumn(
                name: "DueDate",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropColumn(
                name: "ExchangeRate",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropColumn(
                name: "ExpectedDeliveryDate",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropColumn(
                name: "Notes",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropColumn(
                name: "OtherCosts",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropColumn(
                name: "PaymentTerm",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropColumn(
                name: "Status",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropColumn(
                name: "Subtotal",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropColumn(
                name: "SupplierId",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropColumn(
                name: "Tax",
                schema: "dbo",
                table: "Purchase");
        }
    }
}
