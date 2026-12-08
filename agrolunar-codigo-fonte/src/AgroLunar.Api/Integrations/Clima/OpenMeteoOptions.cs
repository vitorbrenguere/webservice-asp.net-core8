using System.ComponentModel.DataAnnotations;

namespace AgroLunar.Api.Integrations.Clima;

/// <summary>Configuração da integração com a Open-Meteo (seção "OpenMeteo").</summary>
public sealed class OpenMeteoOptions
{
    public const string Secao = "OpenMeteo";

    /// <summary>Permite desligar a integração (a API passa a usar só as leituras locais).</summary>
    public bool Habilitado { get; init; } = true;

    [Required, Url]
    public string BaseUrl { get; init; } = "https://api.open-meteo.com/";

    /// <summary>Tempo de vida do cache da previsão por coordenada.</summary>
    [Range(0, 1440)]
    public int CacheMinutos { get; init; } = 60;

    /// <summary>Timeout de cada tentativa HTTP.</summary>
    [Range(1, 60)]
    public int TimeoutSegundos { get; init; } = 5;

    /// <summary>Novas tentativas em falhas transitórias (5xx, 408, 429, timeout).</summary>
    [Range(1, 5)]
    public int Tentativas { get; init; } = 2;

    /// <summary>Atraso base entre tentativas (backoff exponencial com jitter).</summary>
    [Range(1, 10_000)]
    public int AtrasoRetentativaMs { get; init; } = 500;
}
