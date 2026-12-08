using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.Domain.Enums;

namespace AgroLunar.Api.Domain.Agronomia;

public sealed record AlertaDetectado(TipoAlerta Tipo, NivelPrioridade Severidade, string Mensagem, double ValorMedido, double ValorLimite);

/// <summary>
/// Regras que transformam uma leitura em alertas (função pura). Cobrem o risco agronômico
/// (umidade, temperatura) e o desperdício de água (ESG).
/// </summary>
public static class RegrasDeAlerta
{
    private static readonly System.Globalization.CultureInfo PtBr = System.Globalization.CultureInfo.GetCultureInfo("pt-BR");

    /// <summary>Formata mensagens sempre em pt-BR, independentemente da cultura da máquina.</summary>
    private static string T(FormattableString mensagem) => mensagem.ToString(PtBr);

    /// <summary>Consumo acima de 120% da lâmina convencional da cultura é considerado excessivo.</summary>
    public const double FatorConsumoExcessivo = 1.2;

    /// <summary>A partir desta chuva (mm), irrigar no mesmo dia é desperdício.</summary>
    public const double ChuvaSignificativaMm = 10;

    /// <summary>Margem além do limite que eleva a severidade para Alta.</summary>
    private const double MargemCritica = 5;
    private const double MargemTermicaCritica = 3;

    public static IReadOnlyList<AlertaDetectado> Avaliar(LeituraSensor leitura, double areaHectares, CulturaParametro p)
    {
        var alertas = new List<AlertaDetectado>();

        if (leitura.UmidadeSolo < p.UmidadeMinima)
        {
            var severidade = leitura.UmidadeSolo < p.UmidadeMinima - MargemCritica ? NivelPrioridade.Alta : NivelPrioridade.Media;
            alertas.Add(new(TipoAlerta.UmidadeCritica, severidade,
                T($"Umidade do solo em {leitura.UmidadeSolo:F1}%, abaixo do mínimo de {p.UmidadeMinima:F0}% para {p.Cultura}. Risco de estresse hídrico."),
                leitura.UmidadeSolo, p.UmidadeMinima));
        }
        else if (leitura.UmidadeSolo > p.UmidadeMaxima)
        {
            alertas.Add(new(TipoAlerta.ExcessoUmidade, NivelPrioridade.Media,
                T($"Umidade do solo em {leitura.UmidadeSolo:F1}%, acima do máximo de {p.UmidadeMaxima:F0}%. Suspenda a irrigação para evitar encharcamento."),
                leitura.UmidadeSolo, p.UmidadeMaxima));
        }

        if (leitura.TemperaturaAr > p.TemperaturaMaxima)
        {
            var severidade = leitura.TemperaturaAr > p.TemperaturaMaxima + MargemTermicaCritica ? NivelPrioridade.Alta : NivelPrioridade.Media;
            alertas.Add(new(TipoAlerta.EstresseTermico, severidade,
                T($"Temperatura do ar de {leitura.TemperaturaAr:F1} °C, acima do tolerado de {p.TemperaturaMaxima:F0} °C para {p.Cultura}."),
                leitura.TemperaturaAr, p.TemperaturaMaxima));
        }

        var limiteConsumo = p.LaminaConvencionalMmDia * MotorIrrigacao.LitrosPorMmPorHectare * areaHectares * FatorConsumoExcessivo;
        if (leitura.ConsumoAguaLitros > limiteConsumo)
        {
            alertas.Add(new(TipoAlerta.ConsumoExcessivo, NivelPrioridade.Alta,
                T($"Consumo de {leitura.ConsumoAguaLitros:N0} L, acima de {limiteConsumo:N0} L (120% da irrigação convencional). Verifique vazamentos ou o manejo."),
                leitura.ConsumoAguaLitros, Math.Round(limiteConsumo, 0)));
        }

        if (leitura.ConsumoAguaLitros > 0 && leitura.PrecipitacaoMm >= ChuvaSignificativaMm)
        {
            alertas.Add(new(TipoAlerta.IrrigacaoDesnecessaria, NivelPrioridade.Media,
                T($"Irrigação de {leitura.ConsumoAguaLitros:N0} L registrada com {leitura.PrecipitacaoMm:F1} mm de chuva. Água desperdiçada."),
                leitura.PrecipitacaoMm, ChuvaSignificativaMm));
        }

        return alertas;
    }
}
