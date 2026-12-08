using AgroLunar.Api.Domain;
using AgroLunar.Api.Domain.Agronomia;
using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.DTOs;
using AgroLunar.Api.Repositories;
using AgroLunar.Api.Security;
using AgroLunar.Api.ViewModels;
using Microsoft.Extensions.Options;

namespace AgroLunar.Api.Services;

public interface IRelatorioEsgService
{
    Task<RelatorioEsgResponse> GerarHidricoAsync(RelatorioEsgQuery query, CancellationToken ct = default);
}

public sealed class RelatorioEsgService : IRelatorioEsgService
{
    private readonly IRelatorioRepository _relatorios;
    private readonly ITalhaoRepository _talhoes;
    private readonly IParametrosCulturaService _parametros;
    private readonly IUsuarioAtual _usuarioAtual;
    private readonly EsgOptions _options;
    private readonly TimeProvider _relogio;

    public RelatorioEsgService(IRelatorioRepository relatorios, ITalhaoRepository talhoes, IParametrosCulturaService parametros,
        IUsuarioAtual usuarioAtual, IOptions<EsgOptions> options, TimeProvider relogio)
    {
        _relatorios = relatorios;
        _talhoes = talhoes;
        _parametros = parametros;
        _usuarioAtual = usuarioAtual;
        _options = options.Value;
        _relogio = relogio;
    }

    public async Task<RelatorioEsgResponse> GerarHidricoAsync(RelatorioEsgQuery query, CancellationToken ct = default)
    {
        var agora = _relogio.GetUtcNow().UtcDateTime;
        var (de, ate) = ResolverPeriodo(query, agora);

        if (query.TalhaoId is { } talhaoId)
            await _talhoes.ObterAcessivelAsync(talhaoId, _usuarioAtual, ct); // 404 se não puder ver

        var filtro = new FiltroRelatorio(de, ate, _usuarioAtual.FiltroProprietario(), query.TalhaoId);
        var pagina = await _relatorios.AgregarConsumoPaginadoAsync(filtro, query.Pagina, query.TamanhoPagina, ct);
        var todos = await _relatorios.AgregarConsumoAsync(filtro, ct);
        var alertas = await _relatorios.ContarAlertasEsgAsync(de, ate, pagina.Itens.Select(i => i.TalhaoId).ToList(), ct);
        var parametros = await _parametros.ObterTodosAsync(ct);
        var premissas = _options.ParaPremissas();

        double Convencional(AgregadoConsumoTalhao a) =>
            CalculadoraEsg.ConsumoConvencionalLitros(ParametrosDe(parametros, a.Cultura), a.AreaHectares, a.DiasMonitorados);

        var totais = CalculadoraEsg.Calcular(todos.Sum(a => a.ConsumoLitros), todos.Sum(Convencional), premissas);

        var itens = pagina.Mapear(a => new IndicadoresTalhaoResponse
        {
            TalhaoId = a.TalhaoId,
            Nome = a.Nome,
            Cultura = a.Cultura,
            AreaHectares = a.AreaHectares,
            LeiturasNoPeriodo = a.Leituras,
            DiasMonitorados = a.DiasMonitorados,
            UmidadeMediaSolo = Math.Round(a.UmidadeMedia, 1),
            ChuvaTotalMm = Math.Round(a.ChuvaMm, 1),
            DiasChuvaSemIrrigacao = a.DiasChuvaSemIrrigacao,
            ConsumoLitrosPorHectareDia = a.AreaHectares > 0
                ? Math.Round(a.ConsumoLitros / a.AreaHectares / a.DiasMonitorados, 0)
                : 0,
            AlertasEsg = alertas.GetValueOrDefault(a.TalhaoId),
            Indicadores = IndicadoresEsgResponse.De(CalculadoraEsg.Calcular(a.ConsumoLitros, Convencional(a), premissas))
        });

        return new RelatorioEsgResponse
        {
            De = de,
            Ate = ate,
            GeradoEm = agora,
            TalhoesComDados = todos.Count,
            AreaMonitoradaHectares = Math.Round(todos.Sum(a => a.AreaHectares), 2),
            Totais = IndicadoresEsgResponse.De(totais),
            Premissas = new PremissasEsgResponse
            {
                EnergiaBombeamentoKwhPorM3 = premissas.EnergiaKwhPorM3,
                FatorEmissaoKgCo2PorKwh = premissas.FatorEmissaoKgCo2PorKwh,
                CustoEnergiaReaisPorKwh = premissas.CustoEnergiaReaisPorKwh
            },
            Talhoes = PagedResponse<IndicadoresTalhaoResponse>.De(itens)
        };
    }

    /// <summary>Padrão: últimos N dias até agora. Uma data "ate" sem hora inclui o dia inteiro.</summary>
    private (DateTime De, DateTime Ate) ResolverPeriodo(RelatorioEsgQuery query, DateTime agora)
    {
        var ate = query.Ate?.ComoUtc() ?? agora;
        if (query.Ate is not null && ate.TimeOfDay == TimeSpan.Zero)
            ate = ate.AddDays(1).AddTicks(-1);

        var de = query.De?.ComoUtc() ?? ate.Date.AddDays(-(_options.PeriodoPadraoDias - 1));
        return (de, ate);
    }

    private static CulturaParametro ParametrosDe(IReadOnlyDictionary<string, CulturaParametro> todos, string cultura) =>
        todos.TryGetValue(ParametrosCulturaService.Normalizar(cultura), out var p) ? p : CulturaParametro.Generico;
}
