using AgroLunar.Api.Services;
using AgroLunar.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroLunar.Api.Controllers;

/// <summary>Recomendação inteligente de irrigação: quanto irrigar hoje, ou se é melhor esperar a chuva.</summary>
[ApiController]
[Route("api/talhoes/{talhaoId:int}/recomendacao-irrigacao")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
public class RecomendacoesController : ControllerBase
{
    private readonly IRecomendacaoIrrigacaoService _service;

    public RecomendacoesController(IRecomendacaoIrrigacaoService service) => _service = service;

    /// <summary>
    /// Calcula a lâmina e o volume de irrigação recomendados para hoje, cruzando a última leitura
    /// do solo, os parâmetros da cultura e a chuva prevista para as próximas 48h.
    /// </summary>
    /// <remarks>
    /// Decisões possíveis: <c>IrrigarAgora</c>, <c>IrrigarHoje</c>, <c>AdiarIrrigacao</c>, <c>NaoIrrigar</c>.
    /// Também devolve a economia em relação à irrigação convencional e a fase lunar como contexto.
    /// </remarks>
    [HttpGet]
    [ProducesResponseType<RecomendacaoIrrigacaoResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<RecomendacaoIrrigacaoResponse>> Obter(int talhaoId, CancellationToken ct) =>
        Ok(await _service.RecomendarAsync(talhaoId, ct));
}
