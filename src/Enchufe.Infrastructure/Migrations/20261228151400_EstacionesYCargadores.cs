using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Enchufe.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EstacionesYCargadores : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Estaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Direccion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Latitud = table.Column<double>(type: "double precision", nullable: false),
                    Longitud = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estaciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Cargadores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EstacionId = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PotenciaKw = table.Column<decimal>(type: "numeric(5,1)", precision: 5, scale: 1, nullable: false),
                    CentimosPorKwh = table.Column<long>(type: "bigint", nullable: false),
                    Estado = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cargadores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cargadores_Estaciones_EstacionId",
                        column: x => x.EstacionId,
                        principalTable: "Estaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Estaciones",
                columns: new[] { "Id", "Direccion", "Latitud", "Longitud", "Nombre" },
                values: new object[,]
                {
                    { 1, "Passeig Marítim, 100, Castelldefels", 41.265599999999999, 1.9756, "Castelldefels Playa" },
                    { 2, "Carrer de Sants, 50, Barcelona", 41.375700000000002, 2.141, "Barcelona Sants" },
                    { 3, "Avinguda Diagonal, 210, Barcelona", 41.404499999999999, 2.1890000000000001, "Barcelona Glòries" }
                });

            migrationBuilder.InsertData(
                table: "Cargadores",
                columns: new[] { "Id", "CentimosPorKwh", "EstacionId", "Estado", "Nombre", "PotenciaKw" },
                values: new object[,]
                {
                    { 1, 45L, 1, "Libre", "C1", 22m },
                    { 2, 59L, 1, "Libre", "C2", 50m },
                    { 3, 39L, 1, "Libre", "C3", 7.4m },
                    { 4, 45L, 2, "Libre", "C1", 22m },
                    { 5, 39L, 2, "Averiado", "C2", 7.4m },
                    { 6, 59L, 3, "Libre", "C1", 50m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cargadores_EstacionId_Nombre",
                table: "Cargadores",
                columns: new[] { "EstacionId", "Nombre" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cargadores");

            migrationBuilder.DropTable(
                name: "Estaciones");
        }
    }
}
