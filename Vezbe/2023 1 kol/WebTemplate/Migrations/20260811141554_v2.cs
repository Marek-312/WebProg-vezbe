using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebTemplate.Migrations
{
    /// <inheritdoc />
    public partial class v2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_iznamljivanja_knjige_iznamljivacid",
                table: "iznamljivanja");

            migrationBuilder.AddForeignKey(
                name: "FK_iznamljivanja_korisnici_iznamljivacid",
                table: "iznamljivanja",
                column: "iznamljivacid",
                principalTable: "korisnici",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_iznamljivanja_korisnici_iznamljivacid",
                table: "iznamljivanja");

            migrationBuilder.AddForeignKey(
                name: "FK_iznamljivanja_knjige_iznamljivacid",
                table: "iznamljivanja",
                column: "iznamljivacid",
                principalTable: "knjige",
                principalColumn: "id");
        }
    }
}
