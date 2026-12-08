using AgroLunar.Api.Domain;
using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.Domain.Exceptions;
using AgroLunar.Api.DTOs;
using AgroLunar.Api.Repositories;
using AgroLunar.Api.Security;
using AgroLunar.Api.ViewModels;

namespace AgroLunar.Api.Services;

public interface ILeituraSensorService
{
    Task<PagedResponse<LeituraResponse>> ListarAsync(int talhaoId, LeituraListarQuery query, CancellationToken ct = default);
    Task<LeituraResponse> ObterAsync(int talhaoId, long id, CancellationToken ct = default);
    Task<LeituraRegistradaResponse> RegistrarAsync(int talhaoId, RegistrarLeituraRequest request, CancellationToken ct = default);
}

public sealed class LeituraSensorService : ILeituraSensorService
{
    private readonly ILeituraSensorRepository _leituras;
    private readonly ITalhaoRepository _talhoes;
    private readonly IAlertaService _alertas;
    private readonly IUsuarioAtual _usuarioAtual;
    private readonly TimeProvider _relogio;

    public LeituraSensorService(ILeituraSensorRepository leituras, ITalhaoRepository talhoes, IAlertaService alertas,
        IUsuarioAtual usuarioAtual, TimeProvider relogio)
    {
        _leituras = leituras;
        _talhoes = talhoes;
        _alertas = alertas;
        _usuarioAtual = usuarioAtual;
        _relogio = relogio;
    }

    public async Task<PagedResponse<LeituraResponse>> ListarAsync(int talhaoId, LeituraListarQuery query, CancellationToken ct = default)
    {
        await GarantirAcessoAoTalhaoAsync(talhaoId, ct);

        var filtro = new LeituraFiltro(talhaoId, query.Pagina, query.TamanhoPagina,
            query.De?.ComoUtc(), query.Ate?.ComoUtc());

        var pagina = await _leituras.ListarAsync(filtro, ct);
        return PagedResponse<LeituraResponse>.De(pagina.Mapear(l => l.ParaResponse()));
    }

    public async Task<LeituraResponse> ObterAsync(int talhaoId, long id, CancellationToken ct = default)
    {
        await GarantirAcessoAoTalhaoAsync(talhaoId, ct);

        var leitura = await _leituras.ObterPorIdAsync(talhaoId, id, ct)
                      ?? throw new RecursoNaoEncontradoException("Leitura", id);
        return leitura.ParaResponse();
    }

    public async Task<LeituraRegistradaResponse> RegistrarAsync(int talhaoId, RegistrarLeituraRequest request, CancellationToken ct = default)
    {
        var talhao = await _talhoes.ObterAcessivelAsync(talhaoId, _usuarioAtual, ct);

        var leitura = new LeituraSensor
        {
            TalhaoId = talhaoId,
            DataHora = request.DataHora?.ComoUtc() ?? _relogio.GetUtcNow().UtcDateTime,
            UmidadeSolo = request.UmidadeSolo,
            TemperaturaAr = request.TemperaturaAr,
            PrecipitacaoMm = request.PrecipitacaoMm,
            ConsumoAguaLitros = request.ConsumoAguaLitros
        };

        await _leituras.AdicionarAsync(leitura, ct);
        var alertas = await _alertas.AvaliarLeituraAsync(talhao, leitura, ct);

        // Um único SaveChanges: leitura, alertas novos e escalonados são gravados na mesma transação.
        await _leituras.SalvarAlteracoesAsync(ct);

        return new LeituraRegistradaResponse
        {
            Leitura = leitura.ParaResponse(),
            AlertasGerados = alertas.Novos.Select(a => AlertaResponse.De(a, talhao.Nome)).ToList(),
            AlertasEscalonados = alertas.Escalonados.Select(a => AlertaResponse.De(a, talhao.Nome)).ToList()
        };
    }

    /// <summary>Consulta leve (EXISTS) que já aplica a regra de visibilidade por proprietário.</summary>
    private async Task GarantirAcessoAoTalhaoAsync(int talhaoId, CancellationToken ct)
    {
        int? proprietarioId = _usuarioAtual.PodeVerTodosOsTalhoes ? null : _usuarioAtual.Id;
        if (!await _talhoes.ExisteAsync(talhaoId, proprietarioId, ct))
            throw new RecursoNaoEncontradoException("Talhão", talhaoId);
    }
}
