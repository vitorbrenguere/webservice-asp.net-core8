using AgroLunar.Api.Data.Seed;
using AgroLunar.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroLunar.Api.Data.Configurations;

public class CulturaParametroConfiguration : IEntityTypeConfiguration<CulturaParametro>
{
    public void Configure(EntityTypeBuilder<CulturaParametro> builder)
    {
        builder.ToTable("CulturasParametros");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Cultura).HasMaxLength(60).IsRequired();
        builder.HasIndex(c => c.Cultura).IsUnique();

        builder.HasData(DadosIniciais.CulturasParametros);
    }
}
