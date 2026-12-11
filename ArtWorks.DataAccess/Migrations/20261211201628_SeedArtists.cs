using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtWorks.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SeedArtists : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Artists",
                columns: new[] { "Id", "BirthPlace", "BirthYear", "FirstName", "LastName" },
                values: new object[] { 66, "Blankenberge", 1933, "Roger", "Wittewrongel" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 66);
        }
    }
}
