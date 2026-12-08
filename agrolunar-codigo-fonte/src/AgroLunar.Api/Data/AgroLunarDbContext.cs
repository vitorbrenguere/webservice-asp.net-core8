using AgroLunar.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace AgroLunar.Api.Data;

public class AgroLunarDbContext : DbContext
{
    public AgroLunarDbContext(DbContextOptions<AgroLunarDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Talhao> Talhoes => Set<Talhao>();
    public DbSet<LeituraSensor> LeiturasSensores => Set<LeituraSensor>();
    public DbSet<CulturaParametro> CulturasParametros => Set<CulturaParametro>();
    public DbSet<Alerta> Alertas => Set<Alerta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Carrega todas as classes IEntityTypeConfiguration<> da pasta Data/Configurations.
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AgroLunarDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // O banco (datetime2) não guarda o "Kind" do DateTime. Toda data do sistema é UTC;
        // este conversor garante que ela volte do banco marcada como UTC.
        configurationBuilder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    private sealed class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
    {
        public UtcDateTimeConverter()
            : base(v => v.Kind == DateTimeKind.Utc ? v : v.ToUniversalTime(),
                   v => DateTime.SpecifyKind(v, DateTimeKind.Utc)) { }
    }
}
