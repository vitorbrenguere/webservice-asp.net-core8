using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AgroLunar.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaAlertas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Alertas",
                columns: table => new
                {
                    Id = table.Column<long>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TalhaoId = table.Column<int>(type: "INTEGER", nullable: false),
                    LeituraSensorId = table.Column<long>(type: "INTEGER", nullable: true),
                    Tipo = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Severidade = table.Column<int>(type: "INTEGER", nullable: false),
                    Mensagem = table.Column<string>(type: "TEXT", maxLength: 300, nullable: false),
                    ValorMedido = table.Column<double>(type: "REAL", nullable: false),
                    ValorLimite = table.Column<double>(type: "REAL", nullable: false),
                    CriadoEm = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Resolvido = table.Column<bool>(type: "INTEGER", nullable: false),
                    ResolvidoEm = table.Column<DateTime>(type: "TEXT", nullable: true),
                    ResolvidoPorId = table.Column<int>(type: "INTEGER", nullable: true),
                    ObservacaoResolucao = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alertas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Alertas_LeiturasSensores_LeituraSensorId",
                        column: x => x.LeituraSensorId,
                        principalTable: "LeiturasSensores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Alertas_Talhoes_TalhaoId",
                        column: x => x.TalhaoId,
                        principalTable: "Talhoes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Alertas_Usuarios_ResolvidoPorId",
                        column: x => x.ResolvidoPorId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Alertas",
                columns: new[] { "Id", "CriadoEm", "LeituraSensorId", "Mensagem", "ObservacaoResolucao", "Resolvido", "ResolvidoEm", "ResolvidoPorId", "Severidade", "TalhaoId", "Tipo", "ValorLimite", "ValorMedido" },
                values: new object[,]
                {
                    { 1L, new DateTime(2026, 11, 2, 12, 0, 0, 0, DateTimeKind.Utc), 2L, "Umidade do solo em 49,3%, acima do máximo de 45%. Suspenda a irrigação para evitar encharcamento.", "Condição normalizada após ajuste de manejo (dado de demonstração).", true, new DateTime(2026, 11, 3, 14, 0, 0, 0, DateTimeKind.Utc), 2, 2, 1, "ExcessoUmidade", 45.0, 49.299999999999997 },
                    { 2L, new DateTime(2026, 11, 10, 12, 0, 0, 0, DateTimeKind.Utc), 10L, "Umidade do solo em 24,8%, abaixo do mínimo de 25% para Soja. Risco de estresse hídrico.", "Condição normalizada após ajuste de manejo (dado de demonstração).", true, new DateTime(2026, 11, 16, 14, 0, 0, 0, DateTimeKind.Utc), 2, 2, 1, "UmidadeCritica", 25.0, 24.800000000000001 },
                    { 3L, new DateTime(2026, 11, 23, 12, 0, 0, 0, DateTimeKind.Utc), 23L, "Umidade do solo em 47,9%, acima do máximo de 45%. Suspenda a irrigação para evitar encharcamento.", "Condição normalizada após ajuste de manejo (dado de demonstração).", true, new DateTime(2026, 11, 24, 14, 0, 0, 0, DateTimeKind.Utc), 2, 2, 1, "ExcessoUmidade", 45.0, 47.899999999999999 },
                    { 4L, new DateTime(2026, 11, 4, 12, 0, 0, 0, DateTimeKind.Utc), 34L, "Umidade do solo em 23,5%, abaixo do mínimo de 24% para Milho. Risco de estresse hídrico.", "Condição normalizada após ajuste de manejo (dado de demonstração).", true, new DateTime(2026, 11, 9, 14, 0, 0, 0, DateTimeKind.Utc), 2, 2, 2, "UmidadeCritica", 24.0, 23.5 },
                    { 5L, new DateTime(2026, 11, 17, 12, 0, 0, 0, DateTimeKind.Utc), 47L, "Umidade do solo em 49,0%, acima do máximo de 44%. Suspenda a irrigação para evitar encharcamento.", "Condição normalizada após ajuste de manejo (dado de demonstração).", true, new DateTime(2026, 11, 18, 14, 0, 0, 0, DateTimeKind.Utc), 2, 2, 2, "ExcessoUmidade", 44.0, 49.0 },
                    { 6L, new DateTime(2026, 11, 29, 12, 0, 0, 0, DateTimeKind.Utc), 59L, "Umidade do solo em 23,7%, abaixo do mínimo de 24% para Milho. Risco de estresse hídrico.", null, false, null, null, 2, 2, "UmidadeCritica", 24.0, 23.699999999999999 },
                    { 7L, new DateTime(2026, 11, 1, 12, 0, 0, 0, DateTimeKind.Utc), 61L, "Umidade do solo em 22,7%, abaixo do mínimo de 28% para Café. Risco de estresse hídrico.", "Condição normalizada após ajuste de manejo (dado de demonstração).", true, new DateTime(2026, 11, 4, 14, 0, 0, 0, DateTimeKind.Utc), 2, 3, 3, "UmidadeCritica", 28.0, 22.699999999999999 },
                    { 8L, new DateTime(2026, 11, 11, 12, 0, 0, 0, DateTimeKind.Utc), 71L, "Umidade do solo em 49,7%, acima do máximo de 48%. Suspenda a irrigação para evitar encharcamento.", "Condição normalizada após ajuste de manejo (dado de demonstração).", true, new DateTime(2026, 11, 12, 14, 0, 0, 0, DateTimeKind.Utc), 2, 2, 3, "ExcessoUmidade", 48.0, 49.700000000000003 },
                    { 9L, new DateTime(2026, 11, 20, 12, 0, 0, 0, DateTimeKind.Utc), 80L, "Umidade do solo em 27,9%, abaixo do mínimo de 28% para Café. Risco de estresse hídrico.", "Condição normalizada após ajuste de manejo (dado de demonstração).", true, new DateTime(2026, 11, 25, 14, 0, 0, 0, DateTimeKind.Utc), 2, 2, 3, "UmidadeCritica", 28.0, 27.899999999999999 },
                    { 10L, new DateTime(2026, 11, 26, 12, 0, 0, 0, DateTimeKind.Utc), 86L, "Umidade do solo em 22,6%, abaixo do mínimo de 28% para Café. Risco de estresse hídrico.", "Condição normalizada após ajuste de manejo (dado de demonstração).", true, new DateTime(2026, 11, 30, 14, 0, 0, 0, DateTimeKind.Utc), 2, 3, 3, "UmidadeCritica", 28.0, 22.600000000000001 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alertas_LeituraSensorId",
                table: "Alertas",
                column: "LeituraSensorId");

            migrationBuilder.CreateIndex(
                name: "IX_Alertas_Resolvido_Severidade_CriadoEm",
                table: "Alertas",
                columns: new[] { "Resolvido", "Severidade", "CriadoEm" });

            migrationBuilder.CreateIndex(
                name: "IX_Alertas_ResolvidoPorId",
                table: "Alertas",
                column: "ResolvidoPorId");

            migrationBuilder.CreateIndex(
                name: "IX_Alertas_TalhaoId_Resolvido_Tipo",
                table: "Alertas",
                columns: new[] { "TalhaoId", "Resolvido", "Tipo" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Alertas");
        }
    }
}
