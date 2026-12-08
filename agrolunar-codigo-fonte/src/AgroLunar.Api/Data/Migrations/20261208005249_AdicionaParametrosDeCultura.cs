using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AgroLunar.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaParametrosDeCultura : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CulturasParametros",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Cultura = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    UmidadeMinima = table.Column<double>(type: "REAL", nullable: false),
                    UmidadeIdeal = table.Column<double>(type: "REAL", nullable: false),
                    UmidadeMaxima = table.Column<double>(type: "REAL", nullable: false),
                    TemperaturaMaxima = table.Column<double>(type: "REAL", nullable: false),
                    CoeficienteCultura = table.Column<double>(type: "REAL", nullable: false),
                    ProfundidadeRaizMm = table.Column<double>(type: "REAL", nullable: false),
                    LaminaConvencionalMmDia = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CulturasParametros", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "CulturasParametros",
                columns: new[] { "Id", "CoeficienteCultura", "Cultura", "LaminaConvencionalMmDia", "ProfundidadeRaizMm", "TemperaturaMaxima", "UmidadeIdeal", "UmidadeMaxima", "UmidadeMinima" },
                values: new object[,]
                {
                    { 1, 1.05, "Soja", 6.0, 300.0, 35.0, 35.0, 45.0, 25.0 },
                    { 2, 1.1499999999999999, "Milho", 6.5, 400.0, 35.0, 34.0, 44.0, 24.0 },
                    { 3, 0.94999999999999996, "Café", 4.5, 400.0, 32.0, 38.0, 48.0, 28.0 },
                    { 4, 1.05, "Feijão", 5.0, 250.0, 32.0, 36.0, 46.0, 26.0 },
                    { 5, 1.2, "Cana-de-açúcar", 6.0, 500.0, 38.0, 32.0, 42.0, 22.0 },
                    { 6, 1.1000000000000001, "Algodão", 5.5, 400.0, 36.0, 33.0, 43.0, 23.0 }
                });

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 1L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 3L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 4L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 5L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 6L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 7L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 8L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 10L,
                column: "ConsumoAguaLitros",
                value: 2125000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 11L,
                column: "ConsumoAguaLitros",
                value: 2125000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 12L,
                column: "ConsumoAguaLitros",
                value: 2125000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 13L,
                column: "ConsumoAguaLitros",
                value: 2125000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 14L,
                column: "ConsumoAguaLitros",
                value: 2125000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 15L,
                column: "ConsumoAguaLitros",
                value: 2125000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 17L,
                column: "ConsumoAguaLitros",
                value: 2125000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 18L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 19L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 20L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 21L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 22L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 24L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 25L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 26L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 27L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 28L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 29L,
                column: "ConsumoAguaLitros",
                value: 1062500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 31L,
                column: "ConsumoAguaLitros",
                value: 775000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 32L,
                column: "ConsumoAguaLitros",
                value: 1550000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 34L,
                column: "ConsumoAguaLitros",
                value: 1550000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 35L,
                column: "ConsumoAguaLitros",
                value: 1550000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 36L,
                column: "ConsumoAguaLitros",
                value: 1550000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 37L,
                column: "ConsumoAguaLitros",
                value: 1550000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 38L,
                column: "ConsumoAguaLitros",
                value: 1550000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 39L,
                column: "ConsumoAguaLitros",
                value: 1550000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 41L,
                column: "ConsumoAguaLitros",
                value: 775000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 42L,
                column: "ConsumoAguaLitros",
                value: 775000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 43L,
                column: "ConsumoAguaLitros",
                value: 775000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 44L,
                column: "ConsumoAguaLitros",
                value: 775000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 45L,
                column: "ConsumoAguaLitros",
                value: 775000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 46L,
                column: "ConsumoAguaLitros",
                value: 775000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 48L,
                column: "ConsumoAguaLitros",
                value: 775000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 49L,
                column: "ConsumoAguaLitros",
                value: 775000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 50L,
                column: "ConsumoAguaLitros",
                value: 775000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 51L,
                column: "ConsumoAguaLitros",
                value: 775000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 52L,
                column: "ConsumoAguaLitros",
                value: 775000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 53L,
                column: "ConsumoAguaLitros",
                value: 775000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 55L,
                column: "ConsumoAguaLitros",
                value: 775000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 56L,
                column: "ConsumoAguaLitros",
                value: 775000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 57L,
                column: "ConsumoAguaLitros",
                value: 1550000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 58L,
                column: "ConsumoAguaLitros",
                value: 1550000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 59L,
                column: "ConsumoAguaLitros",
                value: 1550000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 60L,
                column: "ConsumoAguaLitros",
                value: 1550000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 61L,
                column: "ConsumoAguaLitros",
                value: 910000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 62L,
                column: "ConsumoAguaLitros",
                value: 910000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 63L,
                column: "ConsumoAguaLitros",
                value: 910000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 65L,
                column: "ConsumoAguaLitros",
                value: 455000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 66L,
                column: "ConsumoAguaLitros",
                value: 455000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 67L,
                column: "ConsumoAguaLitros",
                value: 455000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 68L,
                column: "ConsumoAguaLitros",
                value: 455000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 69L,
                column: "ConsumoAguaLitros",
                value: 455000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 70L,
                column: "ConsumoAguaLitros",
                value: 455000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 72L,
                column: "ConsumoAguaLitros",
                value: 455000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 73L,
                column: "ConsumoAguaLitros",
                value: 455000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 74L,
                column: "ConsumoAguaLitros",
                value: 455000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 75L,
                column: "ConsumoAguaLitros",
                value: 455000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 76L,
                column: "ConsumoAguaLitros",
                value: 455000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 77L,
                column: "ConsumoAguaLitros",
                value: 455000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 79L,
                column: "ConsumoAguaLitros",
                value: 455000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 80L,
                column: "ConsumoAguaLitros",
                value: 910000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 81L,
                column: "ConsumoAguaLitros",
                value: 910000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 82L,
                column: "ConsumoAguaLitros",
                value: 910000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 83L,
                column: "ConsumoAguaLitros",
                value: 910000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 84L,
                column: "ConsumoAguaLitros",
                value: 910000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 86L,
                column: "ConsumoAguaLitros",
                value: 910000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 87L,
                column: "ConsumoAguaLitros",
                value: 910000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 88L,
                column: "ConsumoAguaLitros",
                value: 910000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 89L,
                column: "ConsumoAguaLitros",
                value: 910000.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 90L,
                column: "ConsumoAguaLitros",
                value: 455000.0);

            migrationBuilder.CreateIndex(
                name: "IX_CulturasParametros_Cultura",
                table: "CulturasParametros",
                column: "Cultura",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CulturasParametros");

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 1L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 3L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 4L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 5L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 6L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 7L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 8L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 10L,
                column: "ConsumoAguaLitros",
                value: 14100.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 11L,
                column: "ConsumoAguaLitros",
                value: 14100.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 12L,
                column: "ConsumoAguaLitros",
                value: 14100.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 13L,
                column: "ConsumoAguaLitros",
                value: 14100.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 14L,
                column: "ConsumoAguaLitros",
                value: 14100.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 15L,
                column: "ConsumoAguaLitros",
                value: 14100.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 17L,
                column: "ConsumoAguaLitros",
                value: 14100.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 18L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 19L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 20L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 21L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 22L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 24L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 25L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 26L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 27L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 28L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 29L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 31L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 32L,
                column: "ConsumoAguaLitros",
                value: 12720.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 34L,
                column: "ConsumoAguaLitros",
                value: 12720.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 35L,
                column: "ConsumoAguaLitros",
                value: 12720.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 36L,
                column: "ConsumoAguaLitros",
                value: 12720.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 37L,
                column: "ConsumoAguaLitros",
                value: 12720.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 38L,
                column: "ConsumoAguaLitros",
                value: 12720.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 39L,
                column: "ConsumoAguaLitros",
                value: 12720.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 41L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 42L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 43L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 44L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 45L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 46L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 48L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 49L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 50L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 51L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 52L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 53L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 55L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 56L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 57L,
                column: "ConsumoAguaLitros",
                value: 12720.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 58L,
                column: "ConsumoAguaLitros",
                value: 12720.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 59L,
                column: "ConsumoAguaLitros",
                value: 12720.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 60L,
                column: "ConsumoAguaLitros",
                value: 12720.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 61L,
                column: "ConsumoAguaLitros",
                value: 11184.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 62L,
                column: "ConsumoAguaLitros",
                value: 11184.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 63L,
                column: "ConsumoAguaLitros",
                value: 11184.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 65L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 66L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 67L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 68L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 69L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 70L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 72L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 73L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 74L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 75L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 76L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 77L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 79L,
                column: "ConsumoAguaLitros",
                value: 2500.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 80L,
                column: "ConsumoAguaLitros",
                value: 11184.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 81L,
                column: "ConsumoAguaLitros",
                value: 11184.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 82L,
                column: "ConsumoAguaLitros",
                value: 11184.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 83L,
                column: "ConsumoAguaLitros",
                value: 11184.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 84L,
                column: "ConsumoAguaLitros",
                value: 11184.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 86L,
                column: "ConsumoAguaLitros",
                value: 11184.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 87L,
                column: "ConsumoAguaLitros",
                value: 11184.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 88L,
                column: "ConsumoAguaLitros",
                value: 11184.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 89L,
                column: "ConsumoAguaLitros",
                value: 11184.0);

            migrationBuilder.UpdateData(
                table: "LeiturasSensores",
                keyColumn: "Id",
                keyValue: 90L,
                column: "ConsumoAguaLitros",
                value: 2500.0);
        }
    }
}
