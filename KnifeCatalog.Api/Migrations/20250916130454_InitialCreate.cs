using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KnifeCatalog.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Knives",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Modelo = table.Column<string>(type: "TEXT", nullable: false),
                    Material = table.Column<string>(type: "TEXT", nullable: false),
                    Camadas = table.Column<string>(type: "TEXT", nullable: true),
                    Pegada = table.Column<string>(type: "TEXT", nullable: true),
                    Cabo = table.Column<string>(type: "TEXT", nullable: true),
                    Dimensoes = table.Column<string>(type: "TEXT", nullable: true),
                    Obs = table.Column<string>(type: "TEXT", nullable: true),
                    Foto1 = table.Column<string>(type: "TEXT", nullable: true),
                    Foto2 = table.Column<string>(type: "TEXT", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Knives", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Knives");
        }
    }
}
