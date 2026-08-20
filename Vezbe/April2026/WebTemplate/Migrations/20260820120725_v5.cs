using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebTemplate.Migrations
{
    /// <inheritdoc />
    public partial class v5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ispiti_PolozenIspit_PolozeniIspitId",
                table: "ispiti");

            migrationBuilder.DropForeignKey(
                name: "FK_Studenti_PolozenIspit_PolozeniIspitId",
                table: "Studenti");

            migrationBuilder.DropIndex(
                name: "IX_Studenti_PolozeniIspitId",
                table: "Studenti");

            migrationBuilder.DropIndex(
                name: "IX_ispiti_PolozeniIspitId",
                table: "ispiti");

            migrationBuilder.DropColumn(
                name: "PolozeniIspitId",
                table: "Studenti");

            migrationBuilder.DropColumn(
                name: "PolozeniIspitId",
                table: "ispiti");

            migrationBuilder.CreateIndex(
                name: "IX_PolozenIspit_IspitId",
                table: "PolozenIspit",
                column: "IspitId");

            migrationBuilder.CreateIndex(
                name: "IX_PolozenIspit_StudentId",
                table: "PolozenIspit",
                column: "StudentId");

            migrationBuilder.AddForeignKey(
                name: "FK_PolozenIspit_Studenti_StudentId",
                table: "PolozenIspit",
                column: "StudentId",
                principalTable: "Studenti",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PolozenIspit_ispiti_IspitId",
                table: "PolozenIspit",
                column: "IspitId",
                principalTable: "ispiti",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PolozenIspit_Studenti_StudentId",
                table: "PolozenIspit");

            migrationBuilder.DropForeignKey(
                name: "FK_PolozenIspit_ispiti_IspitId",
                table: "PolozenIspit");

            migrationBuilder.DropIndex(
                name: "IX_PolozenIspit_IspitId",
                table: "PolozenIspit");

            migrationBuilder.DropIndex(
                name: "IX_PolozenIspit_StudentId",
                table: "PolozenIspit");

            migrationBuilder.AddColumn<int>(
                name: "PolozeniIspitId",
                table: "Studenti",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PolozeniIspitId",
                table: "ispiti",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Studenti_PolozeniIspitId",
                table: "Studenti",
                column: "PolozeniIspitId");

            migrationBuilder.CreateIndex(
                name: "IX_ispiti_PolozeniIspitId",
                table: "ispiti",
                column: "PolozeniIspitId");

            migrationBuilder.AddForeignKey(
                name: "FK_ispiti_PolozenIspit_PolozeniIspitId",
                table: "ispiti",
                column: "PolozeniIspitId",
                principalTable: "PolozenIspit",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Studenti_PolozenIspit_PolozeniIspitId",
                table: "Studenti",
                column: "PolozeniIspitId",
                principalTable: "PolozenIspit",
                principalColumn: "Id");
        }
    }
}
