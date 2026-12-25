using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional
#pragma warning disable CA1861 // Generated migration data

namespace DeLaSur.Infrastructure.Migrations;

/// <inheritdoc />
public partial class AddElectronicInvoiceStatuses : Migration
{
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ElectronicInvoiceStatus",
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
                    table.PrimaryKey("PK_ElectronicInvoiceStatus", x => x.Id);
                    table.UniqueConstraint("AK_ElectronicInvoiceStatus_Code", x => x.Code);
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "ElectronicInvoiceStatus",
                columns: new[] { "Id", "Code", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Pending", true, "Pendiente", 1 },
                    { 2, "Processing", true, "Procesando", 2 },
                    { 3, "Accepted", true, "Aceptado", 3 },
                    { 4, "Rejected", true, "Rechazado", 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ElectronicInvoice_Status",
                schema: "dbo",
                table: "ElectronicInvoice",
                column: "Status");

            migrationBuilder.AddForeignKey(
                name: "FK_ElectronicInvoice_ElectronicInvoiceStatus_Status",
                schema: "dbo",
                table: "ElectronicInvoice",
                column: "Status",
                principalSchema: "dbo",
                principalTable: "ElectronicInvoiceStatus",
                principalColumn: "Code",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ElectronicInvoice_ElectronicInvoiceStatus_Status",
                schema: "dbo",
                table: "ElectronicInvoice");

            migrationBuilder.DropTable(
                name: "ElectronicInvoiceStatus",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_ElectronicInvoice_Status",
                schema: "dbo",
                table: "ElectronicInvoice");
        }
    }
