using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional
#pragma warning disable CA1861 // Generated migration data

namespace DeLaSur.Infrastructure.Migrations;
    /// <inheritdoc />
    public partial class AddPurchaseStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PurchaseStatus",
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
                    table.PrimaryKey("PK_PurchaseStatus", x => x.Id);
                    table.UniqueConstraint("AK_PurchaseStatus_Code", x => x.Code);
                });

            migrationBuilder.InsertData(
                schema: "dbo",
                table: "PurchaseStatus",
                columns: new[] { "Id", "Code", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "Pending", true, "Pendiente", 1 },
                    { 2, "Confirmed", true, "Confirmada", 2 },
                    { 3, "Received", true, "Recibida", 3 },
                    { 4, "Cancelled", true, "Cancelada", 4 }
                });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Purchase_PurchaseStatus_Status",
                schema: "dbo",
                table: "Purchase");

            migrationBuilder.DropTable(
                name: "PurchaseStatus",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_Purchase_Status",
                schema: "dbo",
                table: "Purchase");
        }
    }

