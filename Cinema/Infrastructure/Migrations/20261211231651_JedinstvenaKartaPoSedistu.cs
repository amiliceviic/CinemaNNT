using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class JedinstvenaKartaPoSedistu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Karte_ProjekcijaId",
                table: "Karte");

            migrationBuilder.CreateIndex(
                name: "UX_Karte_ProjekcijaId_SedisteId",
                table: "Karte",
                columns: new[] { "ProjekcijaId", "SedisteId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UX_Karte_ProjekcijaId_SedisteId",
                table: "Karte");

            migrationBuilder.CreateIndex(
                name: "IX_Karte_ProjekcijaId",
                table: "Karte",
                column: "ProjekcijaId");
        }
    }
}
