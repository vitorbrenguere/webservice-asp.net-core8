using AgroLunar.Api.Services;
using AgroLunar.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroLunar.Api.Controllers;

/// <summary>Leituras de sensores IoT de um talhão (umidade, temperatura, chuva e consumo de água).</summary>
[ApiController]
[Route("api/talhoes/{talhaoId:int}/leituras")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
public class LeiturasController : ControllerBase
{
    private readonly ILeituraSensorService _service;

    public LeiturasController(ILeituraSensorService service) => _service = service;

    /// <summary>Lista as leituras do talhão, das mais recentes para as mais antigas, com paginação e filtro de período.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResponse<LeituraResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<LeituraResponse>>> Listar(int talhaoId, [FromQuery] LeituraListarQuery query, CancellationToken ct) =>
        Ok(await _service.ListarAsync(talhaoId, query, ct));

    /// <summary>Detalha uma leitura.</summary>
    [HttpGet("{id:long}")]
    [ProducesResponseType<LeituraResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<LeituraResponse>> Obter(int talhaoId, long id, CancellationToken ct) =>
        Ok(await _service.ObterAsync(talhaoId, id, ct));

    /// <summary>Registra uma nova leitura de sensor (ingestão IoT) e devolve os alertas que ela disparou.</summary>
    [HttpPost]
    [ProducesResponseType<LeituraRegistradaResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LeituraRegistradaResponse>> Registrar(int talhaoId, RegistrarLeituraRequest request, CancellationToken ct)
    {
        var registrada = await _service.RegistrarAsync(talhaoId, request, ct);
        return CreatedAtAction(nameof(Obter), new { talhaoId, id = registrada.Leitura.Id }, registrada);
    }
}
