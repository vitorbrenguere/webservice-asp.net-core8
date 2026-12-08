using System.ComponentModel.DataAnnotations;
using AgroLunar.Api.Domain;
using AgroLunar.Api.Domain.Agronomia;

namespace AgroLunar.Api.ViewModels;

public sealed class RelatorioEsgQuery : PaginacaoQuery, IValidatableObject
{
    public const int PeriodoMaximoDias = 366;

    /// <summary>Início do período (UTC). Padrão: 30 dias atrás.</summary>
    public DateTime? De { get; init; }

    /// <summary>Fim do período (UTC). Uma data sem hora inclui o dia inteiro. Padrão: agora.</summary>
    public DateTime? Ate { get; init; }

    /// <summary>Restringe o relatório a um talhão.</summary>
    [Range(1, int.MaxValue)]
    public int? TalhaoId { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (De is null || Ate is null)
            yield break;

        if (De.Value.ComoUtc() > Ate.Value.ComoUtc())
            yield return new ValidationResult("'De' deve ser anterior ou igual a 'Ate'.", new[] { nameof(De), nameof(Ate) });
        else if ((Ate.Value - De.Value).TotalDays > PeriodoMaximoDias)
            yield return new ValidationResult($"O período máximo do relatório é de {PeriodoMaximoDias} dias.", new[] { nameof(De), nameof(Ate) });
    }
}

public sealed class IndicadoresEsgResponse
{
    public double ConsumoRealLitros { get; init; }
    public double ConsumoConvencionalLitros { get; init; }
    public double EconomiaLitros { get; init; }
    public double EconomiaPercentual { get; init; }
    public double AguaEconomizadaM3 { get; init; }
    public double EnergiaEvitadaKwh { get; init; }
    public double EmissaoEvitadaKgCo2 { get; init; }
    public double CustoEvitadoReais { get; init; }
    public ClassificacaoEsg Classificacao { get; init; }

    public static IndicadoresEsgResponse De(IndicadoresHidricos i) => new()
    {
        ConsumoRealLitros = i.ConsumoRealLitros,
        ConsumoConvencionalLitros = i.ConsumoConvencionalLitros,
        EconomiaLitros = i.EconomiaLitros,
        EconomiaPercentual = i.EconomiaPercentual,
        AguaEconomizadaM3 = i.AguaEconomizadaM3,
        EnergiaEvitadaKwh = i.EnergiaEvitadaKwh,
        EmissaoEvitadaKgCo2 = i.EmissaoEvitadaKgCo2,
        CustoEvitadoReais = i.CustoEvitadoReais,
        Classificacao = i.Classificacao
    };
}

public sealed class IndicadoresTalhaoResponse
{
    public int TalhaoId { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string Cultura { get; init; } = string.Empty;
    public double AreaHectares { get; init; }
    public int LeiturasNoPeriodo { get; init; }
    public int DiasMonitorados { get; init; }
    public double UmidadeMediaSolo { get; init; }
    public double ChuvaTotalMm { get; init; }

    /// <summary>Dias com chuva em que a irrigação foi suspensa (água da chuva aproveitada).</summary>
    public int DiasChuvaSemIrrigacao { get; init; }

    /// <summary>Intensidade de uso de água: litros por hectare por dia.</summary>
    public double ConsumoLitrosPorHectareDia { get; init; }

    /// <summary>Alertas de desperdício (consumo excessivo, irrigação com chuva) no período.</summary>
    public int AlertasEsg { get; init; }

    public required IndicadoresEsgResponse Indicadores { get; init; }
}

public sealed class PremissasEsgResponse
{
    public double EnergiaBombeamentoKwhPorM3 { get; init; }
    public double FatorEmissaoKgCo2PorKwh { get; init; }
    public double CustoEnergiaReaisPorKwh { get; init; }
    public string Metodologia { get; init; } =
        "Base de comparação: irrigação convencional por calendário fixo (lâmina diária da cultura × área × dias monitorados). " +
        "Economia convertida em energia de bombeamento, emissões de CO₂ e custo. Valores estimados.";
}

public sealed class RelatorioEsgResponse
{
    public DateTime De { get; init; }
    public DateTime Ate { get; init; }
    public DateTime GeradoEm { get; init; }
    public int TalhoesComDados { get; init; }
    public double AreaMonitoradaHectares { get; init; }
    public required IndicadoresEsgResponse Totais { get; init; }
    public required PremissasEsgResponse Premissas { get; init; }
    public required PagedResponse<IndicadoresTalhaoResponse> Talhoes { get; init; }
}
