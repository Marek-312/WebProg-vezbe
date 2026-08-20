using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebTemplate.Migrations
{
    /// <inheritdoc />
    public partial class v6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PolozenIspit_ispiti_IspitId",
                table: "PolozenIspit");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ispiti",
                table: "ispiti");

            migrationBuilder.DropColumn(
                name: "IspitniRok",
                table: "PolozenIspit");

            migrationBuilder.RenameTable(
                name: "ispiti",
                newName: "Ispiti");

            migrationBuilder.AddColumn<int>(
                name: "IspitniRokId",
                table: "PolozenIspit",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ispiti",
                table: "Ispiti",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "IspitniRokovi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rok = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IspitniRokovi", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PolozenIspit_IspitniRokId",
                table: "PolozenIspit",
                column: "IspitniRokId");

            migrationBuilder.AddForeignKey(
                name: "FK_PolozenIspit_Ispiti_IspitId",
                table: "PolozenIspit",
                column: "IspitId",
                principalTable: "Ispiti",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PolozenIspit_IspitniRokovi_IspitniRokId",
                table: "PolozenIspit",
                column: "IspitniRokId",
                principalTable: "IspitniRokovi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PolozenIspit_Ispiti_IspitId",
                table: "PolozenIspit");

            migrationBuilder.DropForeignKey(
                name: "FK_PolozenIspit_IspitniRokovi_IspitniRokId",
                table: "PolozenIspit");

            migrationBuilder.DropTable(
                name: "IspitniRokovi");

            migrationBuilder.DropIndex(
                name: "IX_PolozenIspit_IspitniRokId",
                table: "PolozenIspit");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Ispiti",
                table: "Ispiti");

            migrationBuilder.DropColumn(
                name: "IspitniRokId",
                table: "PolozenIspit");

            migrationBuilder.RenameTable(
                name: "Ispiti",
                newName: "ispiti");

            migrationBuilder.AddColumn<string>(
                name: "IspitniRok",
                table: "PolozenIspit",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ispiti",
                table: "ispiti",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PolozenIspit_ispiti_IspitId",
                table: "PolozenIspit",
                column: "IspitId",
                principalTable: "ispiti",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
