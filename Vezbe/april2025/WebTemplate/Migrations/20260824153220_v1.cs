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
                name: "SilosiUFabrikama",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FabrikaId = table.Column<int>(type: "int", nullable: false),
                    SilosId = table.Column<int>(type: "int", nullable: false),
                    PopunjenostUTonama = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SilosiUFabrikama", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Fabrike",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SilosUFabriciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fabrike", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fabrike_SilosiUFabrikama_SilosUFabriciId",
                        column: x => x.SilosUFabriciId,
                        principalTable: "SilosiUFabrikama",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Silosi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Naziv = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    kapacitet = table.Column<double>(type: "float", nullable: false),
                    SilosUFabriciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Silosi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Silosi_SilosiUFabrikama_SilosUFabriciId",
                        column: x => x.SilosUFabriciId,
                        principalTable: "SilosiUFabrikama",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Fabrike_SilosUFabriciId",
                table: "Fabrike",
                column: "SilosUFabriciId");

            migrationBuilder.CreateIndex(
                name: "IX_Silosi_SilosUFabriciId",
                table: "Silosi",
                column: "SilosUFabriciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Fabrike");

            migrationBuilder.DropTable(
                name: "Silosi");

            migrationBuilder.DropTable(
                name: "SilosiUFabrikama");
        }
    }
}
