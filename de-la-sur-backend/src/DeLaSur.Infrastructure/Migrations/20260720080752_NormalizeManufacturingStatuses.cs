using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
#pragma warning disable IDE0161

namespace DeLaSur.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeManufacturingStatuses : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                UPDATE [dbo].[ManufacturingOrder]
                SET [Status] = N'Pending'
                WHERE [Status] = N'Draft';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The previous Draft and Pending values cannot be distinguished after normalization.
        }
    }
}
