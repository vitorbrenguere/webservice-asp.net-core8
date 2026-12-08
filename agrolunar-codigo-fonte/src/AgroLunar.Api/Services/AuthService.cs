using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.Domain.Enums;
using AgroLunar.Api.Domain.Exceptions;
using AgroLunar.Api.Repositories;
using AgroLunar.Api.Security;
using AgroLunar.Api.ViewModels;

namespace AgroLunar.Api.Services;

public interface IAuthService
{
    Task<TokenResponse> RegistrarAsync(RegistrarUsuarioRequest request, CancellationToken ct = default);
    Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<UsuarioResponse> ObterPerfilAsync(int usuarioId, CancellationToken ct = default);
}

public sealed class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarios;
    private readonly ISenhaHasher _hasher;
    private readonly ITokenService _tokens;
    private readonly TimeProvider _relogio;
    private readonly ILogger<AuthService> _logger;

    public AuthService(IUsuarioRepository usuarios, ISenhaHasher hasher, ITokenService tokens,
        TimeProvider relogio, ILogger<AuthService> logger)
    {
        _usuarios = usuarios;
        _hasher = hasher;
        _tokens = tokens;
        _relogio = relogio;
        _logger = logger;
    }

    public async Task<TokenResponse> RegistrarAsync(RegistrarUsuarioRequest request, CancellationToken ct = default)
    {
        var email = NormalizarEmail(request.Email);

        if (await _usuarios.EmailExisteAsync(email, ct))
            throw new ConflitoException("Já existe um usuário cadastrado com este e-mail.");

        // Autorregistro sempre cria Produtor: ninguém se promove a Admin pela API pública.
        var usuario = new Usuario
        {
            Nome = request.Nome.Trim(),
            Email = email,
            SenhaHash = _hasher.GerarHash(request.Senha),
            Papel = PapelUsuario.Produtor,
            CriadoEm = _relogio.GetUtcNow().UtcDateTime
        };

        await _usuarios.AdicionarAsync(usuario, ct);
        await _usuarios.SalvarAlteracoesAsync(ct);

        _logger.LogInformation("Usuário {UsuarioId} registrado com papel {Papel}", usuario.Id, usuario.Papel);
        return GerarTokenResponse(usuario);
    }

    public async Task<TokenResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var usuario = await _usuarios.ObterPorEmailAsync(NormalizarEmail(request.Email), ct);

        // Mesma mensagem para "e-mail inexistente" e "senha errada": não revela quais e-mails existem.
        if (usuario is null || !_hasher.Verificar(request.Senha, usuario.SenhaHash))
        {
            _logger.LogWarning("Tentativa de login inválida");
            throw new CredenciaisInvalidasException();
        }

        return GerarTokenResponse(usuario);
    }

    public async Task<UsuarioResponse> ObterPerfilAsync(int usuarioId, CancellationToken ct = default)
    {
        var usuario = await _usuarios.ObterPorIdAsync(usuarioId, ct)
                      ?? throw new RecursoNaoEncontradoException("Usuário", usuarioId);
        return usuario.ParaResponse();
    }

    private TokenResponse GerarTokenResponse(Usuario usuario)
    {
        var (token, expiraEm) = _tokens.GerarToken(usuario);
        return new TokenResponse { AccessToken = token, ExpiraEm = expiraEm, Usuario = usuario.ParaResponse() };
    }

    private static string NormalizarEmail(string email) => email.Trim().ToLowerInvariant();
}
