using AgroLunar.Api.Data.Seed;
using AgroLunar.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroLunar.Api.Data.Configurations;

public class TalhaoConfiguration : IEntityTypeConfiguration<Talhao>
{
    public void Configure(EntityTypeBuilder<Talhao> builder)
    {
        builder.ToTable("Talhoes");
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Nome).HasMaxLength(100).IsRequired();
        builder.Property(t => t.Cultura).HasMaxLength(60).IsRequired();
        builder.Property(t => t.TipoSolo).HasMaxLength(60);

        builder.HasOne(t => t.Proprietario)
               .WithMany(u => u.Talhoes)
               .HasForeignKey(t => t.ProprietarioId)
               .OnDelete(DeleteBehavior.Restrict);

        // Índices que atendem aos filtros da listagem paginada.
        builder.HasIndex(t => t.ProprietarioId);
        builder.HasIndex(t => t.Cultura);

        builder.HasData(DadosIniciais.Talhoes);
    }
}
