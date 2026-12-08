using System.ComponentModel.DataAnnotations;
using AgroLunar.Api.Domain.Enums;

namespace AgroLunar.Api.ViewModels;

public sealed class RegistrarUsuarioRequest
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(120, MinimumLength = 3, ErrorMessage = "O nome deve ter entre 3 e 120 caracteres.")]
    public string Nome { get; init; } = string.Empty;

    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    [StringLength(180)]
    public string Email { get; init; } = string.Empty;

    /// <summary>Mínimo de 8 caracteres, com letra maiúscula, minúscula, número e símbolo.</summary>
    [Required(ErrorMessage = "A senha é obrigatória.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "A senha deve ter entre 8 e 100 caracteres.")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z\d]).+$",
        ErrorMessage = "A senha deve conter letra maiúscula, letra minúscula, número e símbolo.")]
    public string Senha { get; init; } = string.Empty;

    [Required(ErrorMessage = "A confirmação de senha é obrigatória.")]
    [Compare(nameof(Senha), ErrorMessage = "A confirmação não confere com a senha.")]
    public string ConfirmacaoSenha { get; init; } = string.Empty;
}

public sealed class LoginRequest
{
    [Required(ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(ErrorMessage = "E-mail inválido.")]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "A senha é obrigatória.")]
    public string Senha { get; init; } = string.Empty;
}

public sealed class UsuarioResponse
{
    public int Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public PapelUsuario Papel { get; init; }
}

public sealed class TokenResponse
{
    public string AccessToken { get; init; } = string.Empty;
    public string TokenType { get; init; } = "Bearer";
    public DateTime ExpiraEm { get; init; }
    public required UsuarioResponse Usuario { get; init; }
}
