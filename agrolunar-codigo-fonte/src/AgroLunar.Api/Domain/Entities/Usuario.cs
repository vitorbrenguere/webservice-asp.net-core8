using AgroLunar.Api.Domain.Enums;

namespace AgroLunar.Api.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    /// <summary>Hash PBKDF2 da senha. A senha em texto puro nunca é persistida.</summary>
    public string SenhaHash { get; set; } = string.Empty;

    public PapelUsuario Papel { get; set; } = PapelUsuario.Produtor;
    public DateTime CriadoEm { get; set; }

    public ICollection<Talhao> Talhoes { get; set; } = new List<Talhao>();
}
