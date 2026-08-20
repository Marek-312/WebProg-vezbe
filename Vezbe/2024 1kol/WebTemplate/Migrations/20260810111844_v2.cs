using System;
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
            migrationBuilder.CreateTable(
                name: "rezervoari",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    sifra = table.Column<string>(type: "nvarchar(6)", maxLength: 6, nullable: false),
                    zapremina = table.Column<double>(type: "float", nullable: false),
                    temperatura = table.Column<double>(type: "float", nullable: false),
                    DatumPosledjegCiscenja = table.Column<DateTime>(type: "datetime2", nullable: false),
                    frekvencijaCiscenja = table.Column<int>(type: "int", nullable: true),
                    kapacitet = table.Column<int>(type: "int", nullable: false),
                    brojTrenutnihRiba = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_rezervoari", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ribe",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    nazivVrste = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    masa = table.Column<double>(type: "float", nullable: false),
                    godineStarosti = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ribe", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "akvarijumi",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    datumDodavanja = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BrojJedinki = table.Column<int>(type: "int", nullable: false),
                    rezervoarid = table.Column<int>(type: "int", nullable: true),
                    ribaid = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_akvarijumi", x => x.id);
                    table.ForeignKey(
                        name: "FK_akvarijumi_rezervoari_rezervoarid",
                        column: x => x.rezervoarid,
                        principalTable: "rezervoari",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "FK_akvarijumi_ribe_ribaid",
                        column: x => x.ribaid,
                        principalTable: "ribe",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_akvarijumi_rezervoarid",
                table: "akvarijumi",
                column: "rezervoarid");

            migrationBuilder.CreateIndex(
                name: "IX_akvarijumi_ribaid",
                table: "akvarijumi",
                column: "ribaid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "akvarijumi");

            migrationBuilder.DropTable(
                name: "rezervoari");

            migrationBuilder.DropTable(
                name: "ribe");
        }
    }
}
