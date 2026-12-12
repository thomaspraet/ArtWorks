using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ArtWorks.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BirthPlace", "BirthYear" },
                values: new object[] { "Wichelen", 1959 });

            migrationBuilder.UpdateData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 55,
                column: "BirthPlace",
                value: "Waarschoot");

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "ArtistId", "Dimensions", "ImageUrl", "TechnicId", "Title" },
                values: new object[,]
                {
                    { 1, 1, "90 x 65", "~/images/NBAIL001.png", 2, "geen titel" },
                    { 2, 4, "198x220", "~/images/EBAU002.png", 16, "De Avond" },
                    { 3, 4, "245x320", "~/images/EBAU001.png", 16, "Niets is definitief behalve de dood" },
                    { 4, 4, "200x215", "~/images/EBAU003.png", 16, "Dromen zijn de vleugels van de nacht" },
                    { 5, 21, "240x210", "~/images/PDP001.png", 12, "Geisha Hoerke" },
                    { 6, 9, "200x195", "~/images/PBRU001.png", 27, "De zeven leeftijden van de mens" },
                    { 7, 7, "297x210", "~/images/ABER002.png", 27, "geen titel" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.UpdateData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 53,
                columns: new[] { "BirthPlace", "BirthYear" },
                values: new object[] { "", 0 });

            migrationBuilder.UpdateData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 55,
                column: "BirthPlace",
                value: "");
        }
    }
}
