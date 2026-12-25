using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional
#pragma warning disable CA1861 // Generated migration metadata arrays
#pragma warning disable IDE0161 // Keep generated namespace style

namespace DeLaSur.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductCollections : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                schema: "dbo",
                table: "ProductCollection",
                columns: new[] { "Id", "Code", "IsActive", "Name", "SortOrder" },
                values: new object[,]
                {
                    { 1, "NOVIAS", true, "Novias", 1 },
                    { 2, "CLASICOS", true, "Clásicos", 2 },
                    { 3, "MINIMALISTA", true, "Minimalista", 3 },
                    { 4, "ELEGANCIA", true, "Elegancia", 4 },
                    { 5, "CELEBRACIONES", true, "Celebraciones", 5 },
                    { 6, "TEMPORADA", true, "Temporada", 6 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "ProductCollection",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "ProductCollection",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "ProductCollection",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "ProductCollection",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "ProductCollection",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                schema: "dbo",
                table: "ProductCollection",
                keyColumn: "Id",
                keyValue: 6);
        }
    }
}
