using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeLaSur.Infrastructure.Migrations;

    /// <inheritdoc />
    public partial class AddSalePaymentReference : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PaymentReference",
                schema: "dbo",
                table: "Sale",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sale_PaymentReference",
                schema: "dbo",
                table: "Sale",
                column: "PaymentReference",
                unique: true,
                filter: "[PaymentReference] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sale_PaymentReference",
                schema: "dbo",
                table: "Sale");

            migrationBuilder.DropColumn(
                name: "PaymentReference",
                schema: "dbo",
                table: "Sale");
        }
    }
