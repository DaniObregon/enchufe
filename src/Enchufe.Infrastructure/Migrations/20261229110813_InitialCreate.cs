using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Enchufe.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Stations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Address = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Latitude = table.Column<double>(type: "double precision", nullable: false),
                    Longitude = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Chargers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    StationId = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    PowerKw = table.Column<decimal>(type: "numeric(5,1)", precision: 5, scale: 1, nullable: false),
                    CentsPerKwh = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chargers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Chargers_Stations_StationId",
                        column: x => x.StationId,
                        principalTable: "Stations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Stations",
                columns: new[] { "Id", "Address", "Latitude", "Longitude", "Name" },
                values: new object[,]
                {
                    { 1, "Passeig Marítim, 100, Castelldefels", 41.265599999999999, 1.9756, "Castelldefels Playa" },
                    { 2, "Carrer de Sants, 50, Barcelona", 41.375700000000002, 2.141, "Barcelona Sants" },
                    { 3, "Avinguda Diagonal, 210, Barcelona", 41.404499999999999, 2.1890000000000001, "Barcelona Glòries" }
                });

            migrationBuilder.InsertData(
                table: "Chargers",
                columns: new[] { "Id", "CentsPerKwh", "Name", "PowerKw", "StationId", "Status" },
                values: new object[,]
                {
                    { 1, 45L, "C1", 22m, 1, "Available" },
                    { 2, 59L, "C2", 50m, 1, "Available" },
                    { 3, 39L, "C3", 7.4m, 1, "Available" },
                    { 4, 45L, "C1", 22m, 2, "Available" },
                    { 5, 39L, "C2", 7.4m, 2, "OutOfOrder" },
                    { 6, 59L, "C1", 50m, 3, "Available" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Chargers_StationId_Name",
                table: "Chargers",
                columns: new[] { "StationId", "Name" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Chargers");

            migrationBuilder.DropTable(
                name: "Stations");
        }
    }
}
