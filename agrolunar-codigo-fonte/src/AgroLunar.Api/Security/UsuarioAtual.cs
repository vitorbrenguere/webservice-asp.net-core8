using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AgroLunar.Api.Domain.Enums;

namespace AgroLunar.Api.Security;

public sealed class UsuarioAtual : IUsuarioAtual
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UsuarioAtual(IHttpContextAccessor httpContextAccessor) => _httpContextAccessor = httpContextAccessor;

    private ClaimsPrincipal Principal =>
        _httpContextAccessor.HttpContext?.User
        ?? throw new InvalidOperationException("Não há requisição HTTP em andamento.");

    public int Id
    {
        get
        {
            // O JwtBearer mapeia "sub" para NameIdentifier por padrão; aceitamos as duas formas.
            var valor = Principal.FindFirstValue(ClaimTypes.NameIdentifier)
                        ?? Principal.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return int.TryParse(valor, out var id)
                ? id
                : throw new UnauthorizedAccessException("Token sem identificador de usuário.");
        }
    }

    public PapelUsuario Papel =>
        Enum.TryParse<PapelUsuario>(Principal.FindFirstValue(ClaimTypes.Role), out var papel)
            ? papel
            : throw new UnauthorizedAccessException("Token sem papel de usuário.");

    public bool PodeVerTodosOsTalhoes => Papel is PapelUsuario.Admin or PapelUsuario.Agronomo;
}
