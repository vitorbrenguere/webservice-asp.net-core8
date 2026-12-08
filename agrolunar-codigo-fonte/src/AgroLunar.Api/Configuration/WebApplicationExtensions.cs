using AgroLunar.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace AgroLunar.Api.Configuration;

public static class WebApplicationExtensions
{
    /// <summary>
    /// Aplica as migrations pendentes na inicialização (cria o banco no SQL Server e insere o seed).
    /// Pode ser desligado com Database:AplicarMigrationsNaInicializacao=false, caso
    /// prefira rodar "dotnet ef database update" manualmente ou num pipeline de CI/CD.
    /// </summary>
    public static void AplicarMigrations(this WebApplication app)
    {
        if (!app.Configuration.GetValue("Database:AplicarMigrationsNaInicializacao", true))
            return;

        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AgroLunarDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<AgroLunarDbContext>>();

        var pendentes = db.Database.GetPendingMigrations().ToList();
        if (pendentes.Count > 0)
            logger.LogInformation("Aplicando {Quantidade} migration(s): {Migrations}", pendentes.Count, string.Join(", ", pendentes));

        db.Database.Migrate();
    }
}
