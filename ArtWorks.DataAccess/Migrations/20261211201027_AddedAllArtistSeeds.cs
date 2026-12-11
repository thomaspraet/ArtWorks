using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ArtWorks.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddedAllArtistSeeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.UpdateData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 9,
                column: "BirthPlace",
                value: "Girona (ESP)");

            migrationBuilder.InsertData(
                table: "Artists",
                columns: new[] { "Id", "BirthPlace", "BirthYear", "FirstName", "LastName" },
                values: new object[,]
                {
                    { 11, "Gent", 1967, "Randall", "Casaer" },
                    { 12, "", 0, "Roland", "Cobbaut" },
                    { 13, "", 0, "Claire", "Cocquyt" },
                    { 14, "Sint-Niklaas", 1934, "Raf", "Coorevits" },
                    { 15, "Gent", 1950, "Tony", "De Bruycker" },
                    { 16, "Gent", 1974, "Vigdis", "De Cauter" },
                    { 17, "Wenduine", 1927, "Paul", "Decq" },
                    { 18, "Wichelen", 1919, "Jeanne", "De Dijn" },
                    { 19, "Bornem", 1955, "Robert", "De keersmaecker" },
                    { 20, "Aalst", 1934, "Luc", "De Mot" },
                    { 21, "Gent", 1976, "Pieter", "De Poortere" },
                    { 22, "Roeselare", 1951, "Gino", "Dermaut" },
                    { 23, "Aalst", 1953, "Paul", "De Ryck" },
                    { 24, "Aalst", 1916, "Jozef", "De Schrijver" },
                    { 25, "Aalst", 1939, "François", "Deshommes" },
                    { 26, "Aalst", 1938, "Theo", "De Smedt" },
                    { 27, "Aalst", 1952, "Leen", "De Vos" },
                    { 28, "Aalst", 1934, "Frans", "De Vree" },
                    { 29, "Sint-Niklaas", 1942, "Paul", "De Vylder" },
                    { 30, "", 0, "Ignace", "Dierickx" },
                    { 31, "Geraardsbergen", 1968, "Hans", "Droesbeke" },
                    { 32, "Watervliet", 1936, "Ronald", "Ergo" },
                    { 33, "Gent", 0, "", "Expha" },
                    { 34, "Buenos Aires (ARG)", 1907, "Leonor", "Fini" },
                    { 35, "Merksem", 1942, "Rafaël", "Gorsen" },
                    { 36, "Gent", 1951, "Daniël", "Hardyns" },
                    { 37, "Westdorpe (NL)", 1955, "Henri", "Hemelsoet" },
                    { 38, "Aalst", 1931, "Eveline", "Henderickx" },
                    { 39, "", 0, "Carla", "Heuvinck" },
                    { 40, "Aalst", 1941, "Luc", "Hoenraet" },
                    { 41, "Hofstade", 1936, "Achiel", "Hutsebaut" },
                    { 42, "Gent", 1922, "Octave", "Landuyt" },
                    { 43, "Denderbelle", 1927, "Fons", "Macharis" },
                    { 44, "Aalst", 1959, "Mik", "Maes" },
                    { 45, "Nieuwpoort", 1963, "", "MarieAnge" },
                    { 46, "Idegem", 1929, "Frans", "Minnaert" },
                    { 47, "Köln (GER)", 1929, "Wilhelm", "Mechnig" },
                    { 48, "", 0, "Martina", "Mory" },
                    { 49, "Waregem", 1958, "Geert", "Opsomer" },
                    { 50, "Mariakerke", 1932, "Achiel", "Pauwels" },
                    { 51, "Aspelare", 1938, "Dany", "Persoons" },
                    { 52, "Lede", 1870, "Cyriel", "Poep" },
                    { 53, "", 0, "Brigitta", "Praet" },
                    { 54, "Aalst", 1988, "Matteas", "Praet" },
                    { 55, "", 1951, "Paul", "Ryckaert" },
                    { 56, "Sint-Niklaas", 1942, "André", "Roelant" },
                    { 57, "Aalst", 1942, "Walter", "Schelfhout" },
                    { 58, "Dendermonde", 1954, "Guy", "Smet" },
                    { 59, "Borgerhout", 1977, "Jeroom", "Snelders" },
                    { 60, "Aalst", 1929, "Paul", "Van den Abeele" },
                    { 61, "Aalst", 1949, "Guy", "Van den Eeckhaut" },
                    { 62, "Hemiksem", 1927, "Jan", "Van Der Aa" },
                    { 63, "Aalst", 1951, "Jean-Paul", "van der Poorten" },
                    { 64, "Brugge", 1948, "Rika", "Van Dyke" },
                    { 65, "Wetteren", 1979, "Tom", "Verhoeven" },
                    { 67, "Tokyo (JAP)", 1963, "Kimiko", "Yoshida" },
                    { 68, "", 0, "Jacky", "Zegers" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 27);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 28);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 30);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 31);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 32);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 33);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 34);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 35);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 36);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 37);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 38);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 39);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 40);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 41);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 42);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 43);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 44);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 45);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 46);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 47);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 48);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 49);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 50);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 51);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 52);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 53);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 54);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 55);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 56);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 58);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 59);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 60);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 61);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 62);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 63);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 64);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 65);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 67);

            migrationBuilder.DeleteData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 68);

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArtistId = table.Column<int>(type: "int", nullable: false),
                    TechnicId = table.Column<int>(type: "int", nullable: false),
                    Dimensions = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Artists_ArtistId",
                        column: x => x.ArtistId,
                        principalTable: "Artists",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Products_Technics_TechnicId",
                        column: x => x.TechnicId,
                        principalTable: "Technics",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Artists",
                keyColumn: "Id",
                keyValue: 9,
                column: "BirthPlace",
                value: "Girona (Spanje)");

            migrationBuilder.CreateIndex(
                name: "IX_Products_ArtistId",
                table: "Products",
                column: "ArtistId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_TechnicId",
                table: "Products",
                column: "TechnicId");
        }
    }
}
