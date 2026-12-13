using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtWorks.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataforProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                column: "TechnicId",
                value: 2);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7,
                column: "TechnicId",
                value: 27);
        }
    }
}
