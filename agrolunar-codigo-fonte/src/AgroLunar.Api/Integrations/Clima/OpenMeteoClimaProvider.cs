using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace AgroLunar.Api.Integrations.Clima;

/// <summary>
/// Cliente da API pública Open-Meteo (https://open-meteo.com), que não exige chave.
/// Robustez em camadas:
/// <list type="number">
/// <item>retry com backoff, timeout por tentativa e circuit breaker (resilience handler, configurado no DI);</item>
/// <item>cache em memória por coordenada e dia, o que poupa a API externa e reduz a latência;</item>
/// <item>qualquer falha devolve <c>null</c>, e o serviço de domínio usa as leituras locais.</item>
/// </list>
/// </summary>
public sealed class OpenMeteoClimaProvider : IClimaProvider
{
    private const string CamposDiarios =
        "temperature_2m_max,temperature_2m_min,precipitation_sum,precipitation_probability_max,et0_fao_evapotranspiration";

    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;
    private readonly OpenMeteoOptions _options;
    private readonly TimeProvider _relogio;
    private readonly ILogger<OpenMeteoClimaProvider> _logger;

    public OpenMeteoClimaProvider(HttpClient http, IMemoryCache cache, IOptions<OpenMeteoOptions> options,
        TimeProvider relogio, ILogger<OpenMeteoClimaProvider> logger)
    {
        _http = http;
        _cache = cache;
        _options = options.Value;
        _relogio = relogio;
        _logger = logger;
    }

    public async Task<ResultadoPrevisaoClima?> ObterPrevisaoAsync(double latitude, double longitude, int dias, CancellationToken ct = default)
    {
        if (!_options.Habilitado)
            return null;

        var hoje = DateOnly.FromDateTime(_relogio.GetUtcNow().UtcDateTime);

        // Arredondar para 2 casas (~1 km) faz talhões vizinhos compartilharem o cache.
        var chave = string.Create(CultureInfo.InvariantCulture, $"open-meteo:{latitude:F2}:{longitude:F2}:{dias}:{hoje:yyyyMMdd}");
        if (_cache.TryGetValue(chave, out IReadOnlyList<PrevisaoDiaria>? emCache) && emCache is not null)
            return new ResultadoPrevisaoClima(emCache, DoCache: true);

        try
        {
            // InvariantCulture: em pt-BR o separador decimal seria vírgula e quebraria a URL.
            var url = string.Create(CultureInfo.InvariantCulture,
                $"v1/forecast?latitude={latitude:F4}&longitude={longitude:F4}&daily={CamposDiarios}&timezone=UTC&forecast_days={dias}");

            using var resposta = await _http.GetAsync(url, ct);
            resposta.EnsureSuccessStatusCode();

            var corpo = await resposta.Content.ReadFromJsonAsync<OpenMeteoResposta>(ct);
            var previsao = Mapear(corpo);

            if (_options.CacheMinutos > 0)
                _cache.Set(chave, previsao, TimeSpan.FromMinutes(_options.CacheMinutos));

            return new ResultadoPrevisaoClima(previsao, DoCache: false);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            // Falha do provedor externo não derruba a requisição: o chamador aplica o fallback.
            _logger.LogWarning(ex, "Open-Meteo indisponível para ({Latitude}, {Longitude}); usando fallback", latitude, longitude);
            return null;
        }
    }

    private static IReadOnlyList<PrevisaoDiaria> Mapear(OpenMeteoResposta? resposta)
    {
        var d = resposta?.Daily ?? throw new InvalidOperationException("Resposta da Open-Meteo sem o bloco 'daily'.");
        if (d.Time is not { Count: > 0 })
            throw new InvalidOperationException("Resposta da Open-Meteo sem datas.");

        var dias = new List<PrevisaoDiaria>(d.Time.Count);
        for (var i = 0; i < d.Time.Count; i++)
        {
            var max = Valor(d.TemperaturaMaxima, i);
            var min = Valor(d.TemperaturaMinima, i);
            dias.Add(new PrevisaoDiaria(
                DateOnly.Parse(d.Time[i], CultureInfo.InvariantCulture),
                max,
                min,
                max.HasValue && min.HasValue ? Math.Round((max.Value + min.Value) / 2, 1) : null,
                Valor(d.Precipitacao, i) ?? 0,
                Valor(d.ProbabilidadeChuva, i),
                Valor(d.Evapotranspiracao, i)));
        }
        return dias;
    }

    private static double? Valor(IReadOnlyList<double?>? serie, int i) => serie is not null && i < serie.Count ? serie[i] : null;

    // ---- Contrato JSON da Open-Meteo (apenas os campos usados) ----
    private sealed class OpenMeteoResposta
    {
        [JsonPropertyName("daily")] public OpenMeteoDaily? Daily { get; init; }
    }

    private sealed class OpenMeteoDaily
    {
        [JsonPropertyName("time")] public List<string>? Time { get; init; }
        [JsonPropertyName("temperature_2m_max")] public List<double?>? TemperaturaMaxima { get; init; }
        [JsonPropertyName("temperature_2m_min")] public List<double?>? TemperaturaMinima { get; init; }
        [JsonPropertyName("precipitation_sum")] public List<double?>? Precipitacao { get; init; }
        [JsonPropertyName("precipitation_probability_max")] public List<double?>? ProbabilidadeChuva { get; init; }
        [JsonPropertyName("et0_fao_evapotranspiration")] public List<double?>? Evapotranspiracao { get; init; }
    }
}
