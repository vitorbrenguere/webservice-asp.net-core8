using System.ComponentModel.DataAnnotations;
using AgroLunar.Api.Domain.Agronomia;

namespace AgroLunar.Api.Services;

/// <summary>
/// Premissas do relatório ESG (seção "Esg"). São estimativas de referência e devem ser ajustadas
/// à realidade da propriedade (sistema de bombeamento, tarifa) e ao fator de emissão vigente da rede.
/// </summary>
public sealed class EsgOptions
{
    public const string Secao = "Esg";

    /// <summary>Energia para bombear e pressurizar 1 m³ de água de irrigação (kWh/m³).</summary>
    [Range(0, 10)]
    public double EnergiaBombeamentoKwhPorM3 { get; init; } = 0.5;

    /// <summary>Fator médio de emissão da rede elétrica brasileira (kg CO₂/kWh).</summary>
    [Range(0, 2)]
    public double FatorEmissaoKgCo2PorKwh { get; init; } = 0.0385;

    /// <summary>Tarifa média de energia rural (R$/kWh).</summary>
    [Range(0, 10)]
    public double CustoEnergiaReaisPorKwh { get; init; } = 0.75;

    /// <summary>Período padrão do relatório quando não informado (dias).</summary>
    [Range(1, 366)]
    public int PeriodoPadraoDias { get; init; } = 30;

    public PremissasEsg ParaPremissas() => new(EnergiaBombeamentoKwhPorM3, FatorEmissaoKgCo2PorKwh, CustoEnergiaReaisPorKwh);
}
