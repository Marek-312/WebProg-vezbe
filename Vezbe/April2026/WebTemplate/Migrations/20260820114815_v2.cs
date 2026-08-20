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
                name: "FK_ispiti_PolozenIspit_PolozeniIspitId1",
                table: "ispiti");

            migrationBuilder.DropIndex(
                name: "IX_ispiti_PolozeniIspitId1",
                table: "ispiti");

            migrationBuilder.DropColumn(
                name: "PolozeniIspitId1",
                table: "ispiti");

            migrationBuilder.AddColumn<int>(
                name: "PolozeniIspitId",
                table: "Studenti",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Studenti_PolozeniIspitId",
                table: "Studenti",
                column: "PolozeniIspitId");

            migrationBuilder.AddForeignKey(
                name: "FK_Studenti_PolozenIspit_PolozeniIspitId",
                table: "Studenti",
                column: "PolozeniIspitId",
                principalTable: "PolozenIspit",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Studenti_PolozenIspit_PolozeniIspitId",
                table: "Studenti");

            migrationBuilder.DropIndex(
                name: "IX_Studenti_PolozeniIspitId",
                table: "Studenti");

            migrationBuilder.DropColumn(
                name: "PolozeniIspitId",
                table: "Studenti");

            migrationBuilder.AddColumn<int>(
                name: "PolozeniIspitId1",
                table: "ispiti",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ispiti_PolozeniIspitId1",
                table: "ispiti",
                column: "PolozeniIspitId1");

            migrationBuilder.AddForeignKey(
                name: "FK_ispiti_PolozenIspit_PolozeniIspitId1",
                table: "ispiti",
                column: "PolozeniIspitId1",
                principalTable: "PolozenIspit",
                principalColumn: "Id");
        }
    }
}
