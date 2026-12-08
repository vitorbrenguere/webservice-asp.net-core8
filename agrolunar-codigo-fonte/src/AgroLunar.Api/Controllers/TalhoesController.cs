using AgroLunar.Api.Security;
using AgroLunar.Api.Services;
using AgroLunar.Api.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroLunar.Api.Controllers;

/// <summary>
/// Gestão de talhões. Todos os endpoints exigem JWT. Produtores enxergam apenas os
/// próprios talhões; Admin e Agrônomo enxergam todos; só Admin exclui.
/// </summary>
[ApiController]
[Route("api/talhoes")]
[Authorize]
[Produces("application/json")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
public class TalhoesController : ControllerBase
{
    private readonly ITalhaoService _service;

    public TalhoesController(ITalhaoService service) => _service = service;

    /// <summary>Lista talhões com paginação e filtros opcionais por cultura e nome.</summary>
    [HttpGet]
    [ProducesResponseType<PagedResponse<TalhaoResponse>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResponse<TalhaoResponse>>> Listar([FromQuery] TalhaoListarQuery query, CancellationToken ct) =>
        Ok(await _service.ListarAsync(query, ct));

    /// <summary>Detalha um talhão.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<TalhaoResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TalhaoResponse>> Obter(int id, CancellationToken ct) =>
        Ok(await _service.ObterAsync(id, ct));

    /// <summary>Cadastra um talhão.</summary>
    [HttpPost]
    [ProducesResponseType<TalhaoResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TalhaoResponse>> Criar(TalhaoRequest request, CancellationToken ct)
    {
        var criado = await _service.CriarAsync(request, ct);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
    }

    /// <summary>Atualiza todos os dados de um talhão.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<TalhaoResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TalhaoResponse>> Atualizar(int id, TalhaoRequest request, CancellationToken ct) =>
        Ok(await _service.AtualizarAsync(id, request, ct));

    /// <summary>Exclui um talhão e suas leituras. Somente Admin.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Policy = Policies.SomenteAdmin)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remover(int id, CancellationToken ct)
    {
        await _service.RemoverAsync(id, ct);
        return NoContent();
    }
}
