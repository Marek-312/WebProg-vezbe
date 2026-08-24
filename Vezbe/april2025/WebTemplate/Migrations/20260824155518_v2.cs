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
                name: "FK_Fabrike_SilosiUFabrikama_SilosUFabriciId",
                table: "Fabrike");

            migrationBuilder.DropForeignKey(
                name: "FK_Silosi_SilosiUFabrikama_SilosUFabriciId",
                table: "Silosi");

            migrationBuilder.DropIndex(
                name: "IX_Silosi_SilosUFabriciId",
                table: "Silosi");

            migrationBuilder.DropIndex(
                name: "IX_Fabrike_SilosUFabriciId",
                table: "Fabrike");

            migrationBuilder.DropColumn(
                name: "SilosUFabriciId",
                table: "Silosi");

            migrationBuilder.DropColumn(
                name: "SilosUFabriciId",
                table: "Fabrike");

            migrationBuilder.CreateIndex(
                name: "IX_SilosiUFabrikama_FabrikaId",
                table: "SilosiUFabrikama",
                column: "FabrikaId");

            migrationBuilder.CreateIndex(
                name: "IX_SilosiUFabrikama_SilosId",
                table: "SilosiUFabrikama",
                column: "SilosId");

            migrationBuilder.AddForeignKey(
                name: "FK_SilosiUFabrikama_Fabrike_FabrikaId",
                table: "SilosiUFabrikama",
                column: "FabrikaId",
                principalTable: "Fabrike",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SilosiUFabrikama_Silosi_SilosId",
                table: "SilosiUFabrikama",
                column: "SilosId",
                principalTable: "Silosi",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SilosiUFabrikama_Fabrike_FabrikaId",
                table: "SilosiUFabrikama");

            migrationBuilder.DropForeignKey(
                name: "FK_SilosiUFabrikama_Silosi_SilosId",
                table: "SilosiUFabrikama");

            migrationBuilder.DropIndex(
                name: "IX_SilosiUFabrikama_FabrikaId",
                table: "SilosiUFabrikama");

            migrationBuilder.DropIndex(
                name: "IX_SilosiUFabrikama_SilosId",
                table: "SilosiUFabrikama");

            migrationBuilder.AddColumn<int>(
                name: "SilosUFabriciId",
                table: "Silosi",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SilosUFabriciId",
                table: "Fabrike",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Silosi_SilosUFabriciId",
                table: "Silosi",
                column: "SilosUFabriciId");

            migrationBuilder.CreateIndex(
                name: "IX_Fabrike_SilosUFabriciId",
                table: "Fabrike",
                column: "SilosUFabriciId");

            migrationBuilder.AddForeignKey(
                name: "FK_Fabrike_SilosiUFabrikama_SilosUFabriciId",
                table: "Fabrike",
                column: "SilosUFabriciId",
                principalTable: "SilosiUFabrikama",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Silosi_SilosiUFabrikama_SilosUFabriciId",
                table: "Silosi",
                column: "SilosUFabriciId",
                principalTable: "SilosiUFabrikama",
                principalColumn: "Id");
        }
    }
}
