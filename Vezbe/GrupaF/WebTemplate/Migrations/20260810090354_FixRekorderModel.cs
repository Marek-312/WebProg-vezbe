using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebTemplate.Migrations
{
    /// <inheritdoc />
    public partial class FixRekorderModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "discipline",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DatumOdrzavanja = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BrojTakmicara = table.Column<int>(type: "int", nullable: false),
                    opis = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_discipline", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "rekorderi",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    prezIme = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DatumRodjenja = table.Column<DateTime>(type: "datetime2", nullable: false),
                    pol = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    sport = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rekorderi", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "rekordi",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    informacijaOTakmicenju = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DatumDesavanjaRekorda = table.Column<DateTime>(type: "datetime2", nullable: false),
                    rekorderID = table.Column<int>(type: "int", nullable: true),
                    disciplinaID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rekordi", x => x.ID);
                    table.ForeignKey(
                        name: "FK_rekordi_discipline_disciplinaID",
                        column: x => x.disciplinaID,
                        principalTable: "discipline",
                        principalColumn: "ID");
                    table.ForeignKey(
                        name: "FK_rekordi_rekorderi_rekorderID",
                        column: x => x.rekorderID,
                        principalTable: "rekorderi",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_rekordi_disciplinaID",
                table: "rekordi",
                column: "disciplinaID");

            migrationBuilder.CreateIndex(
                name: "IX_rekordi_rekorderID",
                table: "rekordi",
                column: "rekorderID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "rekordi");

            migrationBuilder.DropTable(
                name: "discipline");

            migrationBuilder.DropTable(
                name: "rekorderi");
        }
    }
}
