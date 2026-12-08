namespace AgroLunar.Api.DTOs;

/// <summary>Uma linha por talhão, já agregada pelo banco (GROUP BY TalhaoId).</summary>
public sealed record AgregadoConsumoTalhao(
    int TalhaoId,
    string Nome,
    string Cultura,
    double AreaHectares,
    int Leituras,
    DateTime PrimeiraLeitura,
    DateTime UltimaLeitura,
    double ConsumoLitros,
    double ChuvaMm,
    int DiasChuvaSemIrrigacao,
    double UmidadeMedia)
{
    /// <summary>Dias de calendário entre a primeira e a última leitura (inclusive).</summary>
    public int DiasMonitorados => (UltimaLeitura.Date - PrimeiraLeitura.Date).Days + 1;
}
