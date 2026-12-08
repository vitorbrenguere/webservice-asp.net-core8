using AgroLunar.Api.Domain.Entities;

namespace AgroLunar.Api.Domain.Agronomia;

/// <summary>Selo de eficiência hídrica conforme a economia em relação à irrigação convencional.</summary>
public enum ClassificacaoEsg
{
    /// <summary>Economia de 40% ou mais.</summary>
    A,
    /// <summary>Economia de 25% a 40%.</summary>
    B,
    /// <summary>Economia de 10% a 25%.</summary>
    C,
    /// <summary>Economia abaixo de 10% (ou consumo acima do convencional).</summary>
    D,
    /// <summary>Sem leituras no período.</summary>
    SemDados
}

/// <summary>Fatores de conversão usados no relatório (configuráveis, devem ser revistos periodicamente).</summary>
public sealed record PremissasEsg(double EnergiaKwhPorM3, double FatorEmissaoKgCo2PorKwh, double CustoEnergiaReaisPorKwh);

public sealed record IndicadoresHidricos(
    double ConsumoRealLitros,
    double ConsumoConvencionalLitros,
    double EconomiaLitros,
    double EconomiaPercentual,
    double AguaEconomizadaM3,
    double EnergiaEvitadaKwh,
    double EmissaoEvitadaKgCo2,
    double CustoEvitadoReais,
    ClassificacaoEsg Classificacao);

/// <summary>
/// Indicadores ESG de uso de água (função pura):
/// <code>
/// convencional (L) = lâmina convencional da cultura (mm/dia) × 10.000 × área (ha) × dias monitorados
/// economia (L)     = convencional − consumo real medido pelos sensores
/// energia (kWh)    = economia (m³) × energia de bombeamento por m³
/// CO₂ (kg)         = energia × fator de emissão da rede elétrica
/// </code>
/// Valores negativos indicam consumo acima do convencional.
/// </summary>
public static class CalculadoraEsg
{
    public static double ConsumoConvencionalLitros(CulturaParametro parametros, double areaHectares, int diasMonitorados) =>
        parametros.LaminaConvencionalMmDia * MotorIrrigacao.LitrosPorMmPorHectare * areaHectares * Math.Max(0, diasMonitorados);

    public static IndicadoresHidricos Calcular(double consumoRealLitros, double consumoConvencionalLitros, PremissasEsg premissas)
    {
        if (consumoConvencionalLitros <= 0)
            return new IndicadoresHidricos(Math.Round(consumoRealLitros), 0, 0, 0, 0, 0, 0, 0, ClassificacaoEsg.SemDados);

        var economia = consumoConvencionalLitros - consumoRealLitros;
        var percentual = economia / consumoConvencionalLitros * 100;
        var m3 = economia / 1000;
        var kwh = m3 * premissas.EnergiaKwhPorM3;

        return new IndicadoresHidricos(
            Math.Round(consumoRealLitros, 0),
            Math.Round(consumoConvencionalLitros, 0),
            Math.Round(economia, 0),
            Math.Round(percentual, 1),
            Math.Round(m3, 1),
            Math.Round(kwh, 1),
            Math.Round(kwh * premissas.FatorEmissaoKgCo2PorKwh, 2),
            Math.Round(kwh * premissas.CustoEnergiaReaisPorKwh, 2),
            Classificar(percentual));
    }

    public static ClassificacaoEsg Classificar(double economiaPercentual) => economiaPercentual switch
    {
        >= 40 => ClassificacaoEsg.A,
        >= 25 => ClassificacaoEsg.B,
        >= 10 => ClassificacaoEsg.C,
        _ => ClassificacaoEsg.D
    };
}
