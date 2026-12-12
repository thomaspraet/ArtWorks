using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtWorks.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class AddForeignKeysToProduct : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ArtistId",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "TechnicId",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Products_ArtistId",
                table: "Products",
                column: "ArtistId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_TechnicId",
                table: "Products",
                column: "TechnicId");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Artists_ArtistId",
                table: "Products",
                column: "ArtistId",
                principalTable: "Artists",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_Technics_TechnicId",
                table: "Products",
                column: "TechnicId",
                principalTable: "Technics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Products_Artists_ArtistId",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_Technics_TechnicId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_ArtistId",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_TechnicId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "ArtistId",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "TechnicId",
                table: "Products");
        }
    }
}
