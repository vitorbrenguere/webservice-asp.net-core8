using AgroLunar.Api.Security;
using AgroLunar.Api.Services;
using AgroLunar.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AgroLunar.Api.Controllers;

/// <summary>Autenticação: registro, login (emissão de JWT) e perfil do usuário logado.</summary>
[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUsuarioAtual _usuarioAtual;

    public AuthController(IAuthService authService, IUsuarioAtual usuarioAtual)
    {
        _authService = authService;
        _usuarioAtual = usuarioAtual;
    }

    /// <summary>Cria uma conta de Produtor e já devolve um token de acesso.</summary>
    [HttpPost("registrar")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<TokenResponse>> Registrar(RegistrarUsuarioRequest request, CancellationToken ct)
    {
        var resposta = await _authService.RegistrarAsync(request, ct);
        return CreatedAtAction(nameof(Perfil), resposta);
    }

    /// <summary>Autentica com e-mail e senha e devolve um JWT (Bearer).</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Auth)]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<TokenResponse>> Login(LoginRequest request, CancellationToken ct) =>
        Ok(await _authService.LoginAsync(request, ct));

    /// <summary>Dados do usuário dono do token.</summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType<UsuarioResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UsuarioResponse>> Perfil(CancellationToken ct) =>
        Ok(await _authService.ObterPerfilAsync(_usuarioAtual.Id, ct));
}
