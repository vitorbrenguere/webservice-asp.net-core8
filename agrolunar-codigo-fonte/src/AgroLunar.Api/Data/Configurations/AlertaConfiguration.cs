using AgroLunar.Api.Data.Seed;
using AgroLunar.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroLunar.Api.Data.Configurations;

public class AlertaConfiguration : IEntityTypeConfiguration<Alerta>
{
    public void Configure(EntityTypeBuilder<Alerta> builder)
    {
        builder.ToTable("Alertas");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Tipo).HasConversion<string>().HasMaxLength(30).IsRequired();
        // Severidade como inteiro (1..3) para ordenar por gravidade direto no banco.
        builder.Property(a => a.Severidade).IsRequired();
        builder.Property(a => a.Mensagem).HasMaxLength(300).IsRequired();
        builder.Property(a => a.ObservacaoResolucao).HasMaxLength(500);

        builder.HasOne(a => a.Talhao)
               .WithMany()
               .HasForeignKey(a => a.TalhaoId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Leitura)
               .WithMany()
               .HasForeignKey(a => a.LeituraSensorId)
               .OnDelete(DeleteBehavior.ClientSetNull); // NO ACTION no banco: evita "multiple cascade paths" no SQL Server

        builder.HasOne<Usuario>()
               .WithMany()
               .HasForeignKey(a => a.ResolvidoPorId)
               .OnDelete(DeleteBehavior.Restrict);

        // Deduplicação ("existe alerta aberto deste tipo no talhão?") e listagem por status/gravidade.
        builder.HasIndex(a => new { a.TalhaoId, a.Resolvido, a.Tipo });
        builder.HasIndex(a => new { a.Resolvido, a.Severidade, a.CriadoEm });

        builder.HasData(DadosIniciais.Alertas);
    }
}
