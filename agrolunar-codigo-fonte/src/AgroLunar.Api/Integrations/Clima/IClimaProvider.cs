namespace AgroLunar.Api.Integrations.Clima;

/// <summary>Previsão diária vinda de um provedor de clima.</summary>
public sealed record PrevisaoDiaria(
    DateOnly Data,
    double? TemperaturaMaxima,
    double? TemperaturaMinima,
    double? TemperaturaMedia,
    double PrecipitacaoMm,
    double? ProbabilidadeChuva,
    double? EvapotranspiracaoMm);

public sealed record ResultadoPrevisaoClima(IReadOnlyList<PrevisaoDiaria> Dias, bool DoCache);

/// <summary>Contrato do provedor de clima externo. A implementação atual usa a Open-Meteo.</summary>
public interface IClimaProvider
{
    /// <summary>
    /// Retorna a previsão diária ou <c>null</c> se o provedor estiver indisponível
    /// (timeout, erro HTTP, circuito aberto, resposta inválida). Quem chama decide o fallback.
    /// </summary>
    Task<ResultadoPrevisaoClima?> ObterPrevisaoAsync(double latitude, double longitude, int dias, CancellationToken ct = default);
}
