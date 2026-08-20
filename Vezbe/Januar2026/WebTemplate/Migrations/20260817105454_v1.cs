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
                name: "brendovi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NazivBrenda = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_brendovi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "prodavnice",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NazivProdavnice = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prodavnice", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "odece",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SifraModela = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Slika = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Cena = table.Column<double>(type: "float", nullable: false),
                    BrendId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_odece", x => x.Id);
                    table.ForeignKey(
                        name: "FK_odece_brendovi_BrendId",
                        column: x => x.BrendId,
                        principalTable: "brendovi",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sadrzanja",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OdecaId = table.Column<int>(type: "int", nullable: false),
                    ProdavnicaId = table.Column<int>(type: "int", nullable: false),
                    BrojArtikla = table.Column<int>(type: "int", nullable: false),
                    Velicina = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sadrzanja", x => x.Id);
                    table.ForeignKey(
                        name: "FK_sadrzanja_odece_OdecaId",
                        column: x => x.OdecaId,
                        principalTable: "odece",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_sadrzanja_prodavnice_ProdavnicaId",
                        column: x => x.ProdavnicaId,
                        principalTable: "prodavnice",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_odece_BrendId",
                table: "odece",
                column: "BrendId");

            migrationBuilder.CreateIndex(
                name: "IX_sadrzanja_OdecaId",
                table: "sadrzanja",
                column: "OdecaId");

            migrationBuilder.CreateIndex(
                name: "IX_sadrzanja_ProdavnicaId",
                table: "sadrzanja",
                column: "ProdavnicaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sadrzanja");

            migrationBuilder.DropTable(
                name: "odece");

            migrationBuilder.DropTable(
                name: "prodavnice");

            migrationBuilder.DropTable(
                name: "brendovi");
        }
    }
}
