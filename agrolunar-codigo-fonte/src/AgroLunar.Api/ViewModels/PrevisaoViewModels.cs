using System.ComponentModel.DataAnnotations;
using AgroLunar.Api.Domain.Agronomia;
using AgroLunar.Api.DTOs;

namespace AgroLunar.Api.ViewModels;

public sealed class PrevisaoQuery
{
    /// <summary>Horizonte da previsão em dias (1 a 16, limite da Open-Meteo).</summary>
    [Range(1, 16, ErrorMessage = "O horizonte deve estar entre 1 e 16 dias.")]
    public int Dias { get; init; } = 7;
}

public sealed class FaseLunarResponse
{
    public FaseLunar Fase { get; init; }
    public string Nome { get; init; } = string.Empty;
    public FaseLunarTradicional FaseTradicional { get; init; }
    public double IdadeDias { get; init; }
    public double IluminacaoPercentual { get; init; }
    public DateOnly ProximaLuaNova { get; init; }
    public DateOnly ProximaLuaCheia { get; init; }
    public string ManejoTradicional { get; init; } = string.Empty;
    public string Aviso { get; init; } = CalendarioLunar.Aviso;

    public static FaseLunarResponse De(InfoLunar info) => new()
    {
        Fase = info.Fase,
        Nome = info.Nome,
        FaseTradicional = info.FaseTradicional,
        IdadeDias = info.IdadeDias,
        IluminacaoPercentual = info.IluminacaoPercentual,
        ProximaLuaNova = info.ProximaLuaNova,
        ProximaLuaCheia = info.ProximaLuaCheia,
        ManejoTradicional = info.ManejoTradicional
    };
}

public sealed class PrevisaoDiaResponse
{
    public DateOnly Data { get; init; }
    public double? TemperaturaMaxima { get; init; }
    public double? TemperaturaMinima { get; init; }
    public double? TemperaturaMedia { get; init; }
    public double PrecipitacaoMm { get; init; }
    public double? ProbabilidadeChuva { get; init; }
    public double? EvapotranspiracaoMm { get; init; }

    /// <summary>Fase lunar do dia, como contexto de manejo.</summary>
    public string FaseLunar { get; init; } = string.Empty;
}

public sealed class ResumoPrevisaoResponse
{
    public double ChuvaTotalMm { get; init; }
    public int DiasComChuva { get; init; }
    public double EvapotranspiracaoTotalMm { get; init; }

    /// <summary>Chuva menos evapotranspiração no período. Negativo indica tendência de déficit hídrico.</summary>
    public double BalancoHidricoMm { get; init; }
}

public sealed class PrevisaoTalhaoResponse
{
    public int TalhaoId { get; init; }
    public string NomeTalhao { get; init; } = string.Empty;
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public FonteClima Fonte { get; init; }
    public string? Observacao { get; init; }
    public DateTime GeradoEm { get; init; }
    public required ResumoPrevisaoResponse Resumo { get; init; }
    public required FaseLunarResponse FaseLunarAtual { get; init; }
    public required IReadOnlyList<PrevisaoDiaResponse> Dias { get; init; }
}
