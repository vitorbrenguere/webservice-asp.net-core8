using AgroLunar.Api.Data.Seed;
using AgroLunar.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroLunar.Api.Data.Configurations;

public class LeituraSensorConfiguration : IEntityTypeConfiguration<LeituraSensor>
{
    public void Configure(EntityTypeBuilder<LeituraSensor> builder)
    {
        builder.ToTable("LeiturasSensores");
        builder.HasKey(l => l.Id);

        builder.HasOne(l => l.Talhao)
               .WithMany(t => t.Leituras)
               .HasForeignKey(l => l.TalhaoId)
               .OnDelete(DeleteBehavior.Cascade);

        // Índice composto: a consulta mais comum é "leituras do talhão X no período Y, mais recentes primeiro".
        builder.HasIndex(l => new { l.TalhaoId, l.DataHora });

        builder.HasData(DadosIniciais.Leituras);
    }
}
