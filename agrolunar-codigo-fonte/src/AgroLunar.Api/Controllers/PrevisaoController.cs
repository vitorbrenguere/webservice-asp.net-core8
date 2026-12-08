using AgroLunar.Api.Services;
using AgroLunar.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroLunar.Api.Controllers;

/// <summary>
/// Previsão do tempo do talhão (integração com a Open-Meteo, com cache e fallback para
/// as leituras locais) e o calendário lunar como contexto de manejo.
/// </summary>
[ApiController]
[Route("api/talhoes/{talhaoId:int}/previsao")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
public class PrevisaoController : ControllerBase
{
    private readonly IPrevisaoService _service;

    public PrevisaoController(IPrevisaoService service) => _service = service;

    /// <summary>Previsão diária (chuva, temperatura, evapotranspiração), balanço hídrico e fase lunar.</summary>
    /// <remarks>O campo <c>fonte</c> indica se os dados vieram da Open-Meteo, do cache ou da estimativa local.</remarks>
    [HttpGet]
    [ProducesResponseType<PrevisaoTalhaoResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<PrevisaoTalhaoResponse>> Obter(int talhaoId, [FromQuery] PrevisaoQuery query, CancellationToken ct) =>
        Ok(await _service.ObterAsync(talhaoId, query, ct));
}
