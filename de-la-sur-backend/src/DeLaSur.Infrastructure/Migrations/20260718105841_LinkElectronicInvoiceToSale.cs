using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeLaSur.Infrastructure.Migrations;
    /// <inheritdoc />
    public partial class LinkElectronicInvoiceToSale : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SaleId",
                schema: "dbo",
                table: "ElectronicInvoice",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ElectronicInvoice_SaleId",
                schema: "dbo",
                table: "ElectronicInvoice",
                column: "SaleId");

            migrationBuilder.AddForeignKey(
                name: "FK_ElectronicInvoice_Sale_SaleId",
                schema: "dbo",
                table: "ElectronicInvoice",
                column: "SaleId",
                principalSchema: "dbo",
                principalTable: "Sale",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ElectronicInvoice_Sale_SaleId",
                schema: "dbo",
                table: "ElectronicInvoice");

            migrationBuilder.DropIndex(
                name: "IX_ElectronicInvoice_SaleId",
                schema: "dbo",
                table: "ElectronicInvoice");

            migrationBuilder.DropColumn(
                name: "SaleId",
                schema: "dbo",
                table: "ElectronicInvoice");
        }
    }
