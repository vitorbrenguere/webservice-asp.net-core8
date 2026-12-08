using AgroLunar.Api.Data.Seed;
using AgroLunar.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgroLunar.Api.Data.Configurations;

public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.Nome).HasMaxLength(120).IsRequired();
        builder.Property(u => u.Email).HasMaxLength(180).IsRequired();
        builder.Property(u => u.SenhaHash).HasMaxLength(200).IsRequired();

        // Enum gravado como texto: o banco fica legível e não quebra se a ordem do enum mudar.
        builder.Property(u => u.Papel).HasConversion<string>().HasMaxLength(20).IsRequired();

        builder.HasIndex(u => u.Email).IsUnique();

        builder.HasData(DadosIniciais.Usuarios);
    }
}
