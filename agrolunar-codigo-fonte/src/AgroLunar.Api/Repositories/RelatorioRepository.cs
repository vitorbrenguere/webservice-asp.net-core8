using AgroLunar.Api.Data;
using AgroLunar.Api.Domain.Enums;
using AgroLunar.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AgroLunar.Api.Repositories;

public interface IRelatorioRepository
{
    /// <summary>Página de talhões com as leituras do período agregadas (GROUP BY + OFFSET/FETCH no banco).</summary>
    Task<PagedResult<AgregadoConsumoTalhao>> AgregarConsumoPaginadoAsync(FiltroRelatorio filtro, int pagina, int tamanhoPagina,
        CancellationToken ct = default);

    /// <summary>Todas as linhas agregadas (uma por talhão), usadas para os totais do relatório.</summary>
    Task<IReadOnlyList<AgregadoConsumoTalhao>> AgregarConsumoAsync(FiltroRelatorio filtro, CancellationToken ct = default);

    /// <summary>Quantidade de alertas ESG (consumo excessivo, irrigação desnecessária) por talhão no período.</summary>
    Task<Dictionary<int, int>> ContarAlertasEsgAsync(DateTime de, DateTime ate, IReadOnlyCollection<int> talhaoIds, CancellationToken ct = default);
}

public sealed record FiltroRelatorio(DateTime De, DateTime Ate, int? ProprietarioId, int? TalhaoId);

public sealed class RelatorioRepository : IRelatorioRepository
{
    private static readonly TipoAlerta[] TiposEsg = { TipoAlerta.ConsumoExcessivo, TipoAlerta.IrrigacaoDesnecessaria };

    private readonly AgroLunarDbContext _db;

    public RelatorioRepository(AgroLunarDbContext db) => _db = db;

    public async Task<PagedResult<AgregadoConsumoTalhao>> AgregarConsumoPaginadoAsync(FiltroRelatorio filtro, int pagina,
        int tamanhoPagina, CancellationToken ct = default)
    {
        var resultado = await ConsultaAgregada(filtro)
            .OrderBy(x => x.Nome).ThenBy(x => x.TalhaoId)
            .ToPagedResultAsync(pagina, tamanhoPagina, ct);

        return resultado.Mapear(Converter);
    }

    public async Task<IReadOnlyList<AgregadoConsumoTalhao>> AgregarConsumoAsync(FiltroRelatorio filtro, CancellationToken ct = default) =>
        (await ConsultaAgregada(filtro).ToListAsync(ct)).Select(Converter).ToList();

    public async Task<Dictionary<int, int>> ContarAlertasEsgAsync(DateTime de, DateTime ate, IReadOnlyCollection<int> talhaoIds,
        CancellationToken ct = default)
    {
        if (talhaoIds.Count == 0)
            return new Dictionary<int, int>();

        return await _db.Alertas.AsNoTracking()
            .Where(a => talhaoIds.Contains(a.TalhaoId) && TiposEsg.Contains(a.Tipo) && a.CriadoEm >= de && a.CriadoEm <= ate)
            .GroupBy(a => a.TalhaoId)
            .Select(g => new { TalhaoId = g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.TalhaoId, x => x.Total, ct);
    }

    /// <summary>
    /// Somas, médias e contagens calculadas pelo SQL Server: milhares de leituras viram
    /// uma linha por talhão antes de sair do banco.
    /// </summary>
    private IQueryable<LinhaAgregada> ConsultaAgregada(FiltroRelatorio filtro)
    {
        var leituras = _db.LeiturasSensores.AsNoTracking()
            .Where(l => l.DataHora >= filtro.De && l.DataHora <= filtro.Ate);

        if (filtro.ProprietarioId is { } proprietarioId)
            leituras = leituras.Where(l => l.Talhao!.ProprietarioId == proprietarioId);
        if (filtro.TalhaoId is { } talhaoId)
            leituras = leituras.Where(l => l.TalhaoId == talhaoId);

        return leituras
            .GroupBy(l => new { l.TalhaoId, l.Talhao!.Nome, l.Talhao.Cultura, l.Talhao.AreaHectares })
            .Select(g => new LinhaAgregada
            {
                TalhaoId = g.Key.TalhaoId,
                Nome = g.Key.Nome,
                Cultura = g.Key.Cultura,
                AreaHectares = g.Key.AreaHectares,
                Leituras = g.Count(),
                Primeira = g.Min(l => l.DataHora),
                Ultima = g.Max(l => l.DataHora),
                Consumo = g.Sum(l => l.ConsumoAguaLitros),
                Chuva = g.Sum(l => l.PrecipitacaoMm),
                ChuvaSemIrrigacao = g.Count(l => l.PrecipitacaoMm >= 1 && l.ConsumoAguaLitros == 0),
                Umidade = g.Average(l => l.UmidadeSolo)
            });
    }

    private static AgregadoConsumoTalhao Converter(LinhaAgregada x) => new(
        x.TalhaoId, x.Nome, x.Cultura, x.AreaHectares, x.Leituras,
        DateTime.SpecifyKind(x.Primeira, DateTimeKind.Utc), DateTime.SpecifyKind(x.Ultima, DateTimeKind.Utc),
        x.Consumo, x.Chuva, x.ChuvaSemIrrigacao, x.Umidade);

    /// <summary>Projeção intermediária traduzível para SQL.</summary>
    private sealed class LinhaAgregada
    {
        public int TalhaoId { get; init; }
        public string Nome { get; init; } = string.Empty;
        public string Cultura { get; init; } = string.Empty;
        public double AreaHectares { get; init; }
        public int Leituras { get; init; }
        public DateTime Primeira { get; init; }
        public DateTime Ultima { get; init; }
        public double Consumo { get; init; }
        public double Chuva { get; init; }
        public int ChuvaSemIrrigacao { get; init; }
        public double Umidade { get; init; }
    }
}
