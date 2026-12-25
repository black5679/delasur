using Microsoft.EntityFrameworkCore.Migrations;

#pragma warning disable CA1861
#pragma warning disable IDE0161

#nullable disable

namespace DeLaSur.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MakeSlotTypesGlobal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SlotType_ProductType_ProductTypeId",
                schema: "dbo",
                table: "SlotType");

            migrationBuilder.DropIndex(
                name: "IX_SlotType_ProductTypeId_Code",
                schema: "dbo",
                table: "SlotType");

            migrationBuilder.Sql(
                """
                ;WITH [CanonicalSlot] AS
                (
                    SELECT [Code], MIN([Id]) AS [Id]
                    FROM [dbo].[SlotType]
                    GROUP BY [Code]
                )
                UPDATE [material]
                SET [SlotTypeId] = [canonical].[Id]
                FROM [dbo].[ProductMaterial] AS [material]
                INNER JOIN [dbo].[SlotType] AS [slot] ON [slot].[Id] = [material].[SlotTypeId]
                INNER JOIN [CanonicalSlot] AS [canonical] ON [canonical].[Code] = [slot].[Code];

                ;WITH [CanonicalSlot] AS
                (
                    SELECT [Code], MIN([Id]) AS [Id]
                    FROM [dbo].[SlotType]
                    GROUP BY [Code]
                )
                DELETE [slot]
                FROM [dbo].[SlotType] AS [slot]
                INNER JOIN [CanonicalSlot] AS [canonical] ON [canonical].[Code] = [slot].[Code]
                WHERE [slot].[Id] <> [canonical].[Id];
                """);

            migrationBuilder.DropColumn(
                name: "ProductTypeId",
                schema: "dbo",
                table: "SlotType");

            migrationBuilder.CreateIndex(
                name: "IX_SlotType_Code",
                schema: "dbo",
                table: "SlotType",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SlotType_Code",
                schema: "dbo",
                table: "SlotType");

            migrationBuilder.AddColumn<int>(
                name: "ProductTypeId",
                schema: "dbo",
                table: "SlotType",
                type: "int",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.CreateIndex(
                name: "IX_SlotType_ProductTypeId_Code",
                schema: "dbo",
                table: "SlotType",
                columns: new[] { "ProductTypeId", "Code" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SlotType_ProductType_ProductTypeId",
                schema: "dbo",
                table: "SlotType",
                column: "ProductTypeId",
                principalSchema: "dbo",
                principalTable: "ProductType",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
