using System.ComponentModel.DataAnnotations;

namespace AgroLunar.Api.Security;

/// <summary>Configurações do JWT (seção "Jwt"). Validadas na inicialização: a API não sobe com chave fraca.</summary>
public sealed class JwtOptions
{
    public const string Secao = "Jwt";

    [Required]
    public string Issuer { get; init; } = string.Empty;

    [Required]
    public string Audience { get; init; } = string.Empty;

    /// <summary>Chave simétrica HMAC-SHA256. Mínimo de 32 caracteres (256 bits).</summary>
    [Required, MinLength(32)]
    public string Key { get; init; } = string.Empty;

    [Range(5, 1440)]
    public int ExpiracaoMinutos { get; init; } = 60;
}
