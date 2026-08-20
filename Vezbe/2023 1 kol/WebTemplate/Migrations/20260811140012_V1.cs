using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebTemplate.Migrations
{
    /// <inheritdoc />
    public partial class V1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "knjige",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    naslov = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    datumIzdavanja = table.Column<DateTime>(type: "datetime2", nullable: false),
                    autor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    zanr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    brojPrimerakauBiblioteci = table.Column<int>(type: "int", nullable: false),
                    brojIznamljenihPrimeraka = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_knjige", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "korisnici",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    sifraKorisnika = table.Column<int>(type: "int", nullable: false),
                    ime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    prezIme = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    datumRodjenja = table.Column<DateTime>(type: "datetime2", nullable: true),
                    pol = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    brojIznamljenihKnjiga = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_korisnici", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "iznamljivanja",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    iznamljenaKnjigaid = table.Column<int>(type: "int", nullable: true),
                    iznamljivacid = table.Column<int>(type: "int", nullable: true),
                    brojDanaZaVracanje = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_iznamljivanja", x => x.id);
                    table.ForeignKey(
                        name: "FK_iznamljivanja_knjige_iznamljenaKnjigaid",
                        column: x => x.iznamljenaKnjigaid,
                        principalTable: "knjige",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_iznamljivanja_knjige_iznamljivacid",
                        column: x => x.iznamljivacid,
                        principalTable: "knjige",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_iznamljivanja_iznamljenaKnjigaid",
                table: "iznamljivanja",
                column: "iznamljenaKnjigaid");

            migrationBuilder.CreateIndex(
                name: "IX_iznamljivanja_iznamljivacid",
                table: "iznamljivanja",
                column: "iznamljivacid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "iznamljivanja");

            migrationBuilder.DropTable(
                name: "korisnici");

            migrationBuilder.DropTable(
                name: "knjige");
        }
    }
}
