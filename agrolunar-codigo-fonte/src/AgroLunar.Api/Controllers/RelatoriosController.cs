using AgroLunar.Api.Services;
using AgroLunar.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroLunar.Api.Controllers;

/// <summary>Relatórios ESG de impacto ambiental do manejo de água.</summary>
[ApiController]
[Route("api/relatorios")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
public class RelatoriosController : ControllerBase
{
    private readonly IRelatorioEsgService _service;

    public RelatoriosController(IRelatorioEsgService service) => _service = service;

    /// <summary>
    /// Relatório de eficiência hídrica: consumo real comparado com a irrigação convencional, com
    /// água, energia, CO₂ e custo evitados e o selo de eficiência (A–D). Totais gerais e detalhe paginado por talhão.
    /// </summary>
    [HttpGet("esg-hidrico")]
    [ProducesResponseType<RelatorioEsgResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RelatorioEsgResponse>> EsgHidrico([FromQuery] RelatorioEsgQuery query, CancellationToken ct) =>
        Ok(await _service.GerarHidricoAsync(query, ct));
}
