using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AgroLunar.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 180, nullable: false),
                    SenhaHash = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Papel = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Talhoes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Cultura = table.Column<string>(type: "TEXT", maxLength: 60, nullable: false),
                    AreaHectares = table.Column<double>(type: "REAL", nullable: false),
                    Latitude = table.Column<double>(type: "REAL", nullable: false),
                    Longitude = table.Column<double>(type: "REAL", nullable: false),
                    TipoSolo = table.Column<string>(type: "TEXT", maxLength: 60, nullable: true),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ProprietarioId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Talhoes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Talhoes_Usuarios_ProprietarioId",
                        column: x => x.ProprietarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "LeiturasSensores",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TalhaoId = table.Column<int>(type: "INTEGER", nullable: false),
                    DataHora = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UmidadeSolo = table.Column<double>(type: "REAL", nullable: false),
                    TemperaturaAr = table.Column<double>(type: "REAL", nullable: false),
                    PrecipitacaoMm = table.Column<double>(type: "REAL", nullable: false),
                    ConsumoAguaLitros = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeiturasSensores", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeiturasSensores_Talhoes_TalhaoId",
                        column: x => x.TalhaoId,
                        principalTable: "Talhoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "CriadoEm", "Email", "Nome", "Papel", "SenhaHash" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "admin@agrolunar.com", "Administrador AgroLunar", "Admin", "PBKDF2-SHA256$100000$0Sjf0dzQs9A8jCGCCLbLiQ==$lQq2njXOaRg/mOpIkRQD/t16h2x+pGcGRscNEEV5Iw0=" },
                    { 2, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "agronomo@agrolunar.com", "Ana Agrônoma", "Agronomo", "PBKDF2-SHA256$100000$oGo3ZGKmhk9iNs5+iAod0Q==$e9vk3Taopjzzo9p0kTloAqsudb9OgI26+IX/HpBeNw0=" },
                    { 3, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "produtor@agrolunar.com", "Pedro Produtor", "Produtor", "PBKDF2-SHA256$100000$Lnu8vO6AtKcBc2z2PZh2Rw==$DyaRnnaibB13CC26NvgO6/OKkcJbSA+a4iRlRKapzME=" }
                });

            migrationBuilder.InsertData(
                table: "Talhoes",
                columns: new[] { "Id", "AreaHectares", "CriadoEm", "Cultura", "Latitude", "Longitude", "Nome", "ProprietarioId", "TipoSolo" },
                values: new object[,]
                {
                    { 1, 42.5, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Soja", -22.725300000000001, -47.6492, "Talhão Norte", 3, "Latossolo Vermelho" },
                    { 2, 31.0, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Milho", -22.739100000000001, -47.651000000000003, "Talhão Sul", 3, "Argissolo" },
                    { 3, 18.199999999999999, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Café", -21.210100000000001, -45.001199999999997, "Talhão Encosta", 1, "Latossolo Amarelo" }
                });

            migrationBuilder.InsertData(
                table: "LeiturasSensores",
                columns: new[] { "Id", "ConsumoAguaLitros", "DataHora", "PrecipitacaoMm", "TalhaoId", "TemperaturaAr", "UmidadeSolo" },
                values: new object[,]
                {
                    { 1L, 2500.0, new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 27.800000000000001, 41.899999999999999 },
                    { 2L, 0.0, new DateTime(2026, 11, 2, 12, 0, 0, 0, DateTimeKind.Utc), 20.0, 1, 28.300000000000001, 49.299999999999997 },
                    { 3L, 2500.0, new DateTime(2026, 11, 3, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 28.699999999999999, 40.100000000000001 },
                    { 4L, 2500.0, new DateTime(2026, 11, 4, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 29.0, 38.399999999999999 },
                    { 5L, 2500.0, new DateTime(2026, 11, 5, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 29.0, 36.299999999999997 },
                    { 6L, 2500.0, new DateTime(2026, 11, 6, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 28.800000000000001, 33.899999999999999 },
                    { 7L, 2500.0, new DateTime(2026, 11, 7, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 28.399999999999999, 31.399999999999999 },
                    { 8L, 2500.0, new DateTime(2026, 11, 8, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 27.899999999999999, 29.0 },
                    { 9L, 0.0, new DateTime(2026, 11, 9, 12, 0, 0, 0, DateTimeKind.Utc), 20.0, 1, 27.199999999999999, 34.700000000000003 },
                    { 10L, 14100.0, new DateTime(2026, 11, 10, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 26.399999999999999, 24.800000000000001 },
                    { 11L, 14100.0, new DateTime(2026, 11, 11, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 25.399999999999999, 23.300000000000001 },
                    { 12L, 14100.0, new DateTime(2026, 11, 12, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 24.5, 22.300000000000001 },
                    { 13L, 14100.0, new DateTime(2026, 11, 13, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 23.5, 22.0 },
                    { 14L, 14100.0, new DateTime(2026, 11, 14, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 22.5, 22.300000000000001 },
                    { 15L, 14100.0, new DateTime(2026, 11, 15, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 21.600000000000001, 23.199999999999999 },
                    { 16L, 0.0, new DateTime(2026, 11, 16, 12, 0, 0, 0, DateTimeKind.Utc), 20.0, 1, 20.699999999999999, 32.600000000000001 },
                    { 17L, 14100.0, new DateTime(2026, 11, 17, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 20.100000000000001, 26.5 },
                    { 18L, 2500.0, new DateTime(2026, 11, 18, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 19.5, 28.699999999999999 },
                    { 19L, 2500.0, new DateTime(2026, 11, 19, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 19.199999999999999, 31.199999999999999 },
                    { 20L, 2500.0, new DateTime(2026, 11, 20, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 19.0, 33.700000000000003 },
                    { 21L, 2500.0, new DateTime(2026, 11, 21, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 19.0, 36.0 },
                    { 22L, 2500.0, new DateTime(2026, 11, 22, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 19.300000000000001, 38.200000000000003 },
                    { 23L, 0.0, new DateTime(2026, 11, 23, 12, 0, 0, 0, DateTimeKind.Utc), 20.0, 1, 19.699999999999999, 47.899999999999999 },
                    { 24L, 2500.0, new DateTime(2026, 11, 24, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 20.300000000000001, 41.200000000000003 },
                    { 25L, 2500.0, new DateTime(2026, 11, 25, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 21.0, 41.899999999999999 },
                    { 26L, 2500.0, new DateTime(2026, 11, 26, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 21.899999999999999, 42.0 },
                    { 27L, 2500.0, new DateTime(2026, 11, 27, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 22.800000000000001, 41.399999999999999 },
                    { 28L, 2500.0, new DateTime(2026, 11, 28, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 23.800000000000001, 40.299999999999997 },
                    { 29L, 2500.0, new DateTime(2026, 11, 29, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 1, 24.800000000000001, 38.600000000000001 },
                    { 30L, 0.0, new DateTime(2026, 11, 30, 12, 0, 0, 0, DateTimeKind.Utc), 20.0, 1, 25.800000000000001, 44.600000000000001 },
                    { 31L, 2500.0, new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 29.0, 29.399999999999999 },
                    { 32L, 12720.0, new DateTime(2026, 11, 2, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 28.699999999999999, 27.100000000000001 },
                    { 33L, 0.0, new DateTime(2026, 11, 3, 12, 0, 0, 0, DateTimeKind.Utc), 22.0, 2, 28.300000000000001, 33.100000000000001 },
                    { 34L, 12720.0, new DateTime(2026, 11, 4, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 27.699999999999999, 23.5 },
                    { 35L, 12720.0, new DateTime(2026, 11, 5, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 27.0, 22.5 },
                    { 36L, 12720.0, new DateTime(2026, 11, 6, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 26.100000000000001, 22.0 },
                    { 37L, 12720.0, new DateTime(2026, 11, 7, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 25.199999999999999, 22.199999999999999 },
                    { 38L, 12720.0, new DateTime(2026, 11, 8, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 24.199999999999999, 22.899999999999999 },
                    { 39L, 12720.0, new DateTime(2026, 11, 9, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 23.199999999999999, 24.300000000000001 },
                    { 40L, 0.0, new DateTime(2026, 11, 10, 12, 0, 0, 0, DateTimeKind.Utc), 22.0, 2, 22.199999999999999, 34.100000000000001 },
                    { 41L, 2500.0, new DateTime(2026, 11, 11, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 21.399999999999999, 28.300000000000001 },
                    { 42L, 2500.0, new DateTime(2026, 11, 12, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 20.600000000000001, 30.699999999999999 },
                    { 43L, 2500.0, new DateTime(2026, 11, 13, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 19.899999999999999, 33.200000000000003 },
                    { 44L, 2500.0, new DateTime(2026, 11, 14, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 19.399999999999999, 35.600000000000001 },
                    { 45L, 2500.0, new DateTime(2026, 11, 15, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 19.100000000000001, 37.799999999999997 },
                    { 46L, 2500.0, new DateTime(2026, 11, 16, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 19.0, 39.600000000000001 },
                    { 47L, 0.0, new DateTime(2026, 11, 17, 12, 0, 0, 0, DateTimeKind.Utc), 22.0, 2, 19.100000000000001, 49.0 },
                    { 48L, 2500.0, new DateTime(2026, 11, 18, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 19.399999999999999, 41.799999999999997 },
                    { 49L, 2500.0, new DateTime(2026, 11, 19, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 19.800000000000001, 42.0 },
                    { 50L, 2500.0, new DateTime(2026, 11, 20, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 20.5, 41.600000000000001 },
                    { 51L, 2500.0, new DateTime(2026, 11, 21, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 21.199999999999999, 40.5 },
                    { 52L, 2500.0, new DateTime(2026, 11, 22, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 22.100000000000001, 39.0 },
                    { 53L, 2500.0, new DateTime(2026, 11, 23, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 23.100000000000001, 37.0 },
                    { 54L, 0.0, new DateTime(2026, 11, 24, 12, 0, 0, 0, DateTimeKind.Utc), 22.0, 2, 24.100000000000001, 42.700000000000003 },
                    { 55L, 2500.0, new DateTime(2026, 11, 25, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 25.100000000000001, 32.200000000000003 },
                    { 56L, 2500.0, new DateTime(2026, 11, 26, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 26.0, 29.800000000000001 },
                    { 57L, 12720.0, new DateTime(2026, 11, 27, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 26.899999999999999, 27.399999999999999 },
                    { 58L, 12720.0, new DateTime(2026, 11, 28, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 27.600000000000001, 25.399999999999999 },
                    { 59L, 12720.0, new DateTime(2026, 11, 29, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 28.300000000000001, 23.699999999999999 },
                    { 60L, 12720.0, new DateTime(2026, 11, 30, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 2, 28.699999999999999, 22.600000000000001 },
                    { 61L, 11184.0, new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 26.800000000000001, 22.699999999999999 },
                    { 62L, 11184.0, new DateTime(2026, 11, 2, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 25.899999999999999, 24.0 },
                    { 63L, 11184.0, new DateTime(2026, 11, 3, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 25.0, 25.699999999999999 },
                    { 64L, 0.0, new DateTime(2026, 11, 4, 12, 0, 0, 0, DateTimeKind.Utc), 24.0, 3, 24.0, 35.799999999999997 },
                    { 65L, 2500.0, new DateTime(2026, 11, 5, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 23.0, 30.199999999999999 },
                    { 66L, 2500.0, new DateTime(2026, 11, 6, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 22.0, 32.700000000000003 },
                    { 67L, 2500.0, new DateTime(2026, 11, 7, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 21.100000000000001, 35.100000000000001 },
                    { 68L, 2500.0, new DateTime(2026, 11, 8, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 20.399999999999999, 37.399999999999999 },
                    { 69L, 2500.0, new DateTime(2026, 11, 9, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 19.800000000000001, 39.299999999999997 },
                    { 70L, 2500.0, new DateTime(2026, 11, 10, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 19.300000000000001, 40.799999999999997 },
                    { 71L, 0.0, new DateTime(2026, 11, 11, 12, 0, 0, 0, DateTimeKind.Utc), 24.0, 3, 19.100000000000001, 49.700000000000003 },
                    { 72L, 2500.0, new DateTime(2026, 11, 12, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 19.0, 42.0 },
                    { 73L, 2500.0, new DateTime(2026, 11, 13, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 19.100000000000001, 41.700000000000003 },
                    { 74L, 2500.0, new DateTime(2026, 11, 14, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 19.5, 40.799999999999997 },
                    { 75L, 2500.0, new DateTime(2026, 11, 15, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 20.0, 39.299999999999997 },
                    { 76L, 2500.0, new DateTime(2026, 11, 16, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 20.699999999999999, 37.399999999999999 },
                    { 77L, 2500.0, new DateTime(2026, 11, 17, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 21.5, 35.200000000000003 },
                    { 78L, 0.0, new DateTime(2026, 11, 18, 12, 0, 0, 0, DateTimeKind.Utc), 24.0, 3, 22.399999999999999, 40.700000000000003 },
                    { 79L, 2500.0, new DateTime(2026, 11, 19, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 23.300000000000001, 30.300000000000001 },
                    { 80L, 11184.0, new DateTime(2026, 11, 20, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 24.300000000000001, 27.899999999999999 },
                    { 81L, 11184.0, new DateTime(2026, 11, 21, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 25.300000000000001, 25.699999999999999 },
                    { 82L, 11184.0, new DateTime(2026, 11, 22, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 26.300000000000001, 24.0 },
                    { 83L, 11184.0, new DateTime(2026, 11, 23, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 27.100000000000001, 22.800000000000001 },
                    { 84L, 11184.0, new DateTime(2026, 11, 24, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 27.800000000000001, 22.100000000000001 },
                    { 85L, 0.0, new DateTime(2026, 11, 25, 12, 0, 0, 0, DateTimeKind.Utc), 24.0, 3, 28.399999999999999, 30.100000000000001 },
                    { 86L, 11184.0, new DateTime(2026, 11, 26, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 28.800000000000001, 22.600000000000001 },
                    { 87L, 11184.0, new DateTime(2026, 11, 27, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 29.0, 23.800000000000001 },
                    { 88L, 11184.0, new DateTime(2026, 11, 28, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 29.0, 25.399999999999999 },
                    { 89L, 11184.0, new DateTime(2026, 11, 29, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 28.800000000000001, 27.5 },
                    { 90L, 2500.0, new DateTime(2026, 11, 30, 12, 0, 0, 0, DateTimeKind.Utc), 0.0, 3, 28.399999999999999, 29.899999999999999 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_LeiturasSensores_TalhaoId_DataHora",
                table: "LeiturasSensores",
                columns: new[] { "TalhaoId", "DataHora" });

            migrationBuilder.CreateIndex(
                name: "IX_Talhoes_Cultura",
                table: "Talhoes",
                column: "Cultura");

            migrationBuilder.CreateIndex(
                name: "IX_Talhoes_ProprietarioId",
                table: "Talhoes",
                column: "ProprietarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LeiturasSensores");

            migrationBuilder.DropTable(
                name: "Talhoes");

            migrationBuilder.DropTable(
                name: "Usuarios");
        }
    }
}
