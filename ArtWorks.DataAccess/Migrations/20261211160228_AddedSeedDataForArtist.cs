using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ArtWorks.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddedSeedDataForArtist : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Artists",
                columns: new[] { "Id", "BirthPlace", "BirthYear", "FirstName", "LastName" },
                values: new object[,]
                {
                    { 1, "Antwerpen", 1964, "Nancy", "Bailleux" },
                    { 2, "Yate (UK)", 1974, "", "Banksy" },
                    { 3, "Aalst", 1959, "Gerrit", "Baten" },
                    { 4, "Aalst", 1930, "Etienne", "Bauwens" },
                    { 5, "Aalst", 1961, "Geert", "Bauwens" },
                    { 6, "Aalst", 1938, "René", "Bekaert" },
                    { 7, "Vilvoorde", 1955, "André", "Berner" },
                    { 8, "Reet", 1947, "Walter", "Brems" },
                    { 9, "Girona (ESP)", 1952, "Pedro", "Brugada" },
                    { 10, "Onkerzele", 1944, "André", "Bruylandt" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
