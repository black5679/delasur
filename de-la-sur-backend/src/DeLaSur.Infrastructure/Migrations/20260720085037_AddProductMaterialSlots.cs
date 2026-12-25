using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
#pragma warning disable IDE0161

namespace DeLaSur.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddProductMaterialSlots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Slot",
                schema: "dbo",
                table: "ProductMaterial",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(
                """
                UPDATE [pm]
                SET [Slot] =
                    CASE
                        WHEN EXISTS (
                            SELECT 1
                            FROM [dbo].[Metal] AS [m]
                            WHERE [m].[ItemId] = [pm].[ItemId])
                        THEN N'Metal'
                        WHEN [pm].[Id] = (
                            SELECT MIN([candidate].[Id])
                            FROM [dbo].[ProductMaterial] AS [candidate]
                            WHERE [candidate].[ProductId] = [pm].[ProductId]
                              AND NOT EXISTS (
                                  SELECT 1
                                  FROM [dbo].[Metal] AS [candidateMetal]
                                  WHERE [candidateMetal].[ItemId] = [candidate].[ItemId]))
                        THEN N'CenterGem'
                        ELSE N'SideGems'
                    END
                FROM [dbo].[ProductMaterial] AS [pm];
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Slot",
                schema: "dbo",
                table: "ProductMaterial");
        }
    }
}
