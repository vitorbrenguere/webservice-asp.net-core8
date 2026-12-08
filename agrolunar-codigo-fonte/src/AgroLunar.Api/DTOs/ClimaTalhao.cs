using AgroLunar.Api.Integrations.Clima;

namespace AgroLunar.Api.DTOs;

/// <summary>De onde vieram os dados de clima usados no cálculo.</summary>
public enum FonteClima
{
    /// <summary>Consulta online à Open-Meteo.</summary>
    OpenMeteo,

    /// <summary>Previsão da Open-Meteo reaproveitada do cache.</summary>
    OpenMeteoCache,

    /// <summary>Fallback: estimativa por persistência a partir das leituras recentes dos sensores.</summary>
    LeiturasLocais
}

public sealed record ClimaTalhao(IReadOnlyList<PrevisaoDiaria> Dias, FonteClima Fonte, string? Observacao);
