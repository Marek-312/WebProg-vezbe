using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebTemplate.Migrations
{
    /// <inheritdoc />
    public partial class v1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PolozenIspit",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IspitId = table.Column<int>(type: "int", nullable: false),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    Ocena = table.Column<int>(type: "int", nullable: false),
                    IspitniRok = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PolozenIspit", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Studenti",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Indeks = table.Column<int>(type: "int", nullable: false),
                    Ime = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Prezime = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Studenti", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ispiti",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NazivIspita = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PolozeniIspitId = table.Column<int>(type: "int", nullable: true),
                    PolozeniIspitId1 = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ispiti", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ispiti_PolozenIspit_PolozeniIspitId",
                        column: x => x.PolozeniIspitId,
                        principalTable: "PolozenIspit",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ispiti_PolozenIspit_PolozeniIspitId1",
                        column: x => x.PolozeniIspitId1,
                        principalTable: "PolozenIspit",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ispiti_PolozeniIspitId",
                table: "ispiti",
                column: "PolozeniIspitId");

            migrationBuilder.CreateIndex(
                name: "IX_ispiti_PolozeniIspitId1",
                table: "ispiti",
                column: "PolozeniIspitId1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ispiti");

            migrationBuilder.DropTable(
                name: "Studenti");

            migrationBuilder.DropTable(
                name: "PolozenIspit");
        }
    }
}
