using AgroLunar.Api.Domain.Agronomia;
using AgroLunar.Api.Domain.Enums;
using AgroLunar.Api.DTOs;

namespace AgroLunar.Api.ViewModels;

public sealed class EconomiaAguaResponse
{
    /// <summary>Quanto a irrigação convencional (calendário fixo) aplicaria hoje.</summary>
    public double VolumeConvencionalLitros { get; init; }

    /// <summary>Convencional − recomendado. Positivo = água poupada.</summary>
    public double EconomiaLitros { get; init; }

    public double EconomiaPercentual { get; init; }
}

public sealed class LeituraBaseResponse
{
    public long Id { get; init; }
    public DateTime DataHora { get; init; }
    public double UmidadeSolo { get; init; }
    public double TemperaturaAr { get; init; }

    /// <summary>True se a leitura tem mais de 48h: a recomendação pode não refletir o solo agora.</summary>
    public bool Desatualizada { get; init; }
}

public sealed class RecomendacaoIrrigacaoResponse
{
    public int TalhaoId { get; init; }
    public string NomeTalhao { get; init; } = string.Empty;
    public string Cultura { get; init; } = string.Empty;

    /// <summary>True quando a cultura não tem parâmetros cadastrados e foram usados valores genéricos.</summary>
    public bool ParametrosGenericos { get; init; }

    public DecisaoIrrigacao Decisao { get; init; }
    public NivelPrioridade Prioridade { get; init; }
    public double LaminaRecomendadaMm { get; init; }
    public double VolumeRecomendadoLitros { get; init; }

    public double UmidadeMinima { get; init; }
    public double UmidadeIdeal { get; init; }
    public double UmidadeMaxima { get; init; }
    public double DeficitSoloMm { get; init; }
    public double EvapotranspiracaoCulturaMm { get; init; }
    public double ChuvaPrevista48hMm { get; init; }
    public double ChuvaEfetivaMm { get; init; }

    public required EconomiaAguaResponse Economia { get; init; }
    public required IReadOnlyList<string> Justificativas { get; init; }
    public required LeituraBaseResponse LeituraBase { get; init; }
    public FonteClima FonteClima { get; init; }

    /// <summary>Contexto de manejo tradicional: não influencia a decisão técnica.</summary>
    public required FaseLunarResponse FaseLunar { get; init; }

    public DateTime GeradoEm { get; init; }
}
