using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KnifeCatalog.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialPostgres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Foto3",
                table: "Knives",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Referencia",
                table: "Knives",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Foto3",
                table: "Knives");

            migrationBuilder.DropColumn(
                name: "Referencia",
                table: "Knives");
        }
    }
}
