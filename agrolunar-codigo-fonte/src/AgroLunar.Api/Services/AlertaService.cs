using AgroLunar.Api.Domain.Agronomia;
using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.Domain.Exceptions;
using AgroLunar.Api.DTOs;
using AgroLunar.Api.Repositories;
using AgroLunar.Api.Security;
using AgroLunar.Api.ViewModels;

namespace AgroLunar.Api.Services;

public interface IAlertaService
{
    Task<PagedResponse<AlertaResponse>> ListarAsync(AlertaListarQuery query, CancellationToken ct = default);
    Task<AlertaResponse> ObterAsync(long id, CancellationToken ct = default);
    Task<ResumoAlertasResponse> ResumirAsync(CancellationToken ct = default);
    Task<AlertaResponse> ResolverAsync(long id, ResolverAlertaRequest request, CancellationToken ct = default);

    /// <summary>
    /// Avalia a leitura com as <see cref="RegrasDeAlerta"/> e registra as mudanças na unidade
    /// de trabalho, sem salvar: quem chama grava leitura e alertas numa única transação.
    /// </summary>
    Task<AvaliacaoAlertas> AvaliarLeituraAsync(Talhao talhao, LeituraSensor leitura, CancellationToken ct = default);
}

/// <summary>Alertas criados e alertas abertos que foram agravados por uma leitura.</summary>
public sealed record AvaliacaoAlertas(IReadOnlyList<Alerta> Novos, IReadOnlyList<Alerta> Escalonados);

public sealed class AlertaService : IAlertaService
{
    private readonly IAlertaRepository _alertas;
    private readonly IParametrosCulturaService _parametros;
    private readonly IUsuarioAtual _usuarioAtual;
    private readonly TimeProvider _relogio;
    private readonly ILogger<AlertaService> _logger;

    public AlertaService(IAlertaRepository alertas, IParametrosCulturaService parametros, IUsuarioAtual usuarioAtual,
        TimeProvider relogio, ILogger<AlertaService> logger)
    {
        _alertas = alertas;
        _parametros = parametros;
        _usuarioAtual = usuarioAtual;
        _relogio = relogio;
        _logger = logger;
    }

    public async Task<PagedResponse<AlertaResponse>> ListarAsync(AlertaListarQuery query, CancellationToken ct = default)
    {
        var filtro = new AlertaFiltro(query.Pagina, query.TamanhoPagina, _usuarioAtual.FiltroProprietario(),
            query.TalhaoId, query.Tipo, query.Severidade, query.Resolvido);

        var pagina = await _alertas.ListarAsync(filtro, ct);
        return PagedResponse<AlertaResponse>.De(pagina.Mapear(AlertaResponse.De));
    }

    public async Task<AlertaResponse> ObterAsync(long id, CancellationToken ct = default) =>
        AlertaResponse.De(await ObterAcessivelAsync(id, rastrear: false, ct));

    public async Task<ResumoAlertasResponse> ResumirAsync(CancellationToken ct = default)
    {
        var resumo = await _alertas.ResumirAbertosAsync(_usuarioAtual.FiltroProprietario(), ct);
        return new ResumoAlertasResponse
        {
            TotalAbertos = resumo.TotalAbertos,
            TalhoesAfetados = resumo.TalhoesAfetados,
            PorSeveridade = resumo.PorSeveridade,
            PorTipo = resumo.PorTipo
        };
    }

    public async Task<AlertaResponse> ResolverAsync(long id, ResolverAlertaRequest request, CancellationToken ct = default)
    {
        var alerta = await ObterAcessivelAsync(id, rastrear: true, ct);
        if (alerta.Resolvido)
            throw new ConflitoException($"O alerta {id} já foi resolvido em {alerta.ResolvidoEm:dd/MM/yyyy HH:mm} UTC.");

        alerta.Resolver(_usuarioAtual.Id, _relogio.GetUtcNow().UtcDateTime, request.Observacao);
        await _alertas.SalvarAlteracoesAsync(ct);

        _logger.LogInformation("Alerta {AlertaId} resolvido pelo usuário {UsuarioId}", id, _usuarioAtual.Id);
        return AlertaResponse.De(alerta);
    }

    public async Task<AvaliacaoAlertas> AvaliarLeituraAsync(Talhao talhao, LeituraSensor leitura, CancellationToken ct = default)
    {
        var (parametros, _) = await _parametros.ObterAsync(talhao.Cultura, ct);
        var detectados = RegrasDeAlerta.Avaliar(leitura, talhao.AreaHectares, parametros);
        if (detectados.Count == 0)
            return new AvaliacaoAlertas(Array.Empty<Alerta>(), Array.Empty<Alerta>());

        var abertos = (await _alertas.ObterAbertosAsync(talhao.Id, ct))
            .GroupBy(a => a.Tipo)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(a => a.CriadoEm).First());

        var novos = new List<Alerta>();
        var escalonados = new List<Alerta>();

        foreach (var d in detectados)
        {
            if (abertos.TryGetValue(d.Tipo, out var existente))
            {
                // Deduplicação: já há alerta aberto desse tipo. Só é atualizado se a situação piorou.
                if (existente.Escalonar(d.Severidade, d.Mensagem, d.ValorMedido, leitura))
                    escalonados.Add(existente);
                continue;
            }

            var alerta = new Alerta
            {
                TalhaoId = talhao.Id,
                Leitura = leitura, // navegação: o EF grava a leitura primeiro e preenche o FK
                Tipo = d.Tipo,
                Severidade = d.Severidade,
                Mensagem = d.Mensagem,
                ValorMedido = d.ValorMedido,
                ValorLimite = d.ValorLimite,
                CriadoEm = _relogio.GetUtcNow().UtcDateTime
            };
            _alertas.Adicionar(alerta);
            novos.Add(alerta);
        }

        if (escalonados.Count > 0)
            _logger.LogWarning("Talhão {TalhaoId}: {Quantidade} alerta(s) escalonado(s) para severidade maior", talhao.Id, escalonados.Count);

        return new AvaliacaoAlertas(novos, escalonados);
    }

    private async Task<Alerta> ObterAcessivelAsync(long id, bool rastrear, CancellationToken ct)
    {
        var alerta = await _alertas.ObterPorIdAsync(id, rastrear, ct);
        if (alerta?.Talhao is null || !_usuarioAtual.PodeAcessar(alerta.Talhao))
            throw new RecursoNaoEncontradoException("Alerta", id);
        return alerta;
    }
}
