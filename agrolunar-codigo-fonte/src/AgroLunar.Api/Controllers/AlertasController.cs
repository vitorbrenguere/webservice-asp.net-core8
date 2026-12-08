using AgroLunar.Api.Services;
using AgroLunar.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroLunar.Api.Controllers;

/// <summary>
/// Alertas gerados automaticamente a cada leitura de sensor: risco agronômico (umidade e
/// temperatura) e desperdício de água (ESG). Produtores veem apenas os alertas dos próprios talhões.
/// </summary>
[ApiController]
[Route("api/alertas")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
public class AlertasController : ControllerBase
{
    private readonly IAlertaService _service;

    public AlertasController(IAlertaService service) => _service = service;

    /// <summary>Lista alertas com paginação: abertos e mais graves primeiro.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResponse<AlertaResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<AlertaResponse>>> Listar([FromQuery] AlertaListarQuery query, CancellationToken ct) =>
        Ok(await _service.ListarAsync(query, ct));

    /// <summary>Painel: total de alertas abertos por severidade e por tipo.</summary>
    [HttpGet("resumo")]
    [ProducesResponseType<ResumoAlertasResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ResumoAlertasResponse>> Resumo(CancellationToken ct) =>
        Ok(await _service.ResumirAsync(ct));

    /// <summary>Detalha um alerta.</summary>
    [HttpGet("{id:long}")]
    [ProducesResponseType<AlertaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AlertaResponse>> Obter(long id, CancellationToken ct) =>
        Ok(await _service.ObterAsync(id, ct));

    /// <summary>Marca o alerta como resolvido, registrando quem resolveu, quando e o que foi feito.</summary>
    [HttpPatch("{id:long}/resolver")]
    [ProducesResponseType<AlertaResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AlertaResponse>> Resolver(long id, ResolverAlertaRequest request, CancellationToken ct) =>
        Ok(await _service.ResolverAsync(id, request, ct));
}
