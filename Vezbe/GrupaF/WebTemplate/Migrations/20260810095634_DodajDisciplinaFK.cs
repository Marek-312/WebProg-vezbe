using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebTemplate.Migrations
{
    /// <inheritdoc />
    public partial class DodajDisciplinaFK : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_rekordi_discipline_disciplinaID",
                table: "rekordi");

            migrationBuilder.DropForeignKey(
                name: "FK_rekordi_rekorderi_rekorderID",
                table: "rekordi");

            migrationBuilder.RenameColumn(
                name: "rekorderID",
                table: "rekordi",
                newName: "RekorderID");

            migrationBuilder.RenameColumn(
                name: "disciplinaID",
                table: "rekordi",
                newName: "DisciplinaID");

            migrationBuilder.RenameIndex(
                name: "IX_rekordi_rekorderID",
                table: "rekordi",
                newName: "IX_rekordi_RekorderID");

            migrationBuilder.RenameIndex(
                name: "IX_rekordi_disciplinaID",
                table: "rekordi",
                newName: "IX_rekordi_DisciplinaID");

            migrationBuilder.AddForeignKey(
                name: "FK_rekordi_discipline_DisciplinaID",
                table: "rekordi",
                column: "DisciplinaID",
                principalTable: "discipline",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_rekordi_rekorderi_RekorderID",
                table: "rekordi",
                column: "RekorderID",
                principalTable: "rekorderi",
                principalColumn: "ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_rekordi_discipline_DisciplinaID",
                table: "rekordi");

            migrationBuilder.DropForeignKey(
                name: "FK_rekordi_rekorderi_RekorderID",
                table: "rekordi");

            migrationBuilder.RenameColumn(
                name: "RekorderID",
                table: "rekordi",
                newName: "rekorderID");

            migrationBuilder.RenameColumn(
                name: "DisciplinaID",
                table: "rekordi",
                newName: "disciplinaID");

            migrationBuilder.RenameIndex(
                name: "IX_rekordi_RekorderID",
                table: "rekordi",
                newName: "IX_rekordi_rekorderID");

            migrationBuilder.RenameIndex(
                name: "IX_rekordi_DisciplinaID",
                table: "rekordi",
                newName: "IX_rekordi_disciplinaID");

            migrationBuilder.AddForeignKey(
                name: "FK_rekordi_discipline_disciplinaID",
                table: "rekordi",
                column: "disciplinaID",
                principalTable: "discipline",
                principalColumn: "ID");

            migrationBuilder.AddForeignKey(
                name: "FK_rekordi_rekorderi_rekorderID",
                table: "rekordi",
                column: "rekorderID",
                principalTable: "rekorderi",
                principalColumn: "ID");
        }
    }
}
