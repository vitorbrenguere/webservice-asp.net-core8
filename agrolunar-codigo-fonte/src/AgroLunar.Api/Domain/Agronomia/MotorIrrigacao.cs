using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.Domain.Enums;

namespace AgroLunar.Api.Domain.Agronomia;

public enum DecisaoIrrigacao
{
    /// <summary>Umidade abaixo do mínimo: irrigar o quanto antes.</summary>
    IrrigarAgora,

    /// <summary>Há déficit hídrico e a chuva prevista não o cobre.</summary>
    IrrigarHoje,

    /// <summary>Há déficit, mas a chuva prevista nas próximas 48h deve cobri-lo.</summary>
    AdiarIrrigacao,

    /// <summary>Umidade adequada ou excessiva: irrigar seria desperdício.</summary>
    NaoIrrigar
}

public sealed record EntradaIrrigacao(
    CulturaParametro Parametros,
    double UmidadeAtual,
    double AreaHectares,
    double ChuvaPrevista48hMm,
    double Et0Mm);

public sealed record ResultadoIrrigacao(
    DecisaoIrrigacao Decisao,
    NivelPrioridade Prioridade,
    double LaminaMm,
    double VolumeLitros,
    double EvapotranspiracaoCulturaMm,
    double ChuvaEfetivaMm,
    double DeficitSoloMm,
    double VolumeConvencionalLitros,
    double EconomiaLitros,
    double EconomiaPercentual,
    IReadOnlyList<string> Justificativas);

/// <summary>
/// Regra central de irrigação (função pura, sem I/O), baseada no balanço hídrico simplificado (FAO-56):
/// <code>
/// déficit do solo (mm) = (umidade ideal − umidade atual) / 100 × profundidade das raízes
/// ETc (mm)             = ET0 × Kc
/// chuva efetiva (mm)   = 80% da chuva prevista nas próximas 48h
/// lâmina (mm)          = déficit + ETc − chuva efetiva   (limitada a 12 mm/dia)
/// volume (L)           = lâmina × 10.000 × área (ha)     (1 mm em 1 ha = 10 m³)
/// </code>
/// </summary>
public static class MotorIrrigacao
{
    private static readonly System.Globalization.CultureInfo PtBr = System.Globalization.CultureInfo.GetCultureInfo("pt-BR");

    /// <summary>Formata mensagens sempre em pt-BR, independentemente da cultura da máquina.</summary>
    private static string T(FormattableString mensagem) => mensagem.ToString(PtBr);

    public const double FatorChuvaEfetiva = 0.8;
    public const double LaminaMaximaDiariaMm = 12;
    public const double LitrosPorMmPorHectare = 10_000;

    public static ResultadoIrrigacao Calcular(EntradaIrrigacao e)
    {
        var p = e.Parametros;
        var justificativas = new List<string>();

        var etc = Math.Max(0, e.Et0Mm * p.CoeficienteCultura);
        var chuvaEfetiva = Math.Max(0, e.ChuvaPrevista48hMm) * FatorChuvaEfetiva;
        var deficit = Math.Max(0, (p.UmidadeIdeal - e.UmidadeAtual) / 100 * p.ProfundidadeRaizMm);
        var necessidadeLiquida = deficit + etc - chuvaEfetiva;

        DecisaoIrrigacao decisao;
        NivelPrioridade prioridade;
        double lamina;

        if (e.UmidadeAtual >= p.UmidadeMaxima)
        {
            decisao = DecisaoIrrigacao.NaoIrrigar;
            prioridade = NivelPrioridade.Baixa;
            lamina = 0;
            justificativas.Add(T($"Umidade de {e.UmidadeAtual:F1}% está acima do máximo de {p.UmidadeMaxima:F0}% para {p.Cultura}: irrigar causaria encharcamento e perda de água por drenagem."));
        }
        else if (e.UmidadeAtual < p.UmidadeMinima)
        {
            // Estresse hídrico: irriga mesmo com chuva prevista, ao menos o suficiente para sair da zona crítica.
            var deficitAteMinimo = (p.UmidadeMinima - e.UmidadeAtual) / 100 * p.ProfundidadeRaizMm;
            decisao = DecisaoIrrigacao.IrrigarAgora;
            prioridade = NivelPrioridade.Alta;
            lamina = Limitar(Math.Max(necessidadeLiquida, deficitAteMinimo));
            justificativas.Add(T($"Umidade de {e.UmidadeAtual:F1}% está abaixo do mínimo de {p.UmidadeMinima:F0}%: risco de estresse hídrico."));
            if (chuvaEfetiva > 0)
                justificativas.Add(T($"A chuva prevista ({e.ChuvaPrevista48hMm:F1} mm) foi descontada, mas não chega a tempo de evitar o estresse."));
        }
        else if (e.UmidadeAtual >= p.UmidadeIdeal)
        {
            decisao = DecisaoIrrigacao.NaoIrrigar;
            prioridade = NivelPrioridade.Baixa;
            lamina = 0;
            justificativas.Add(T($"Umidade de {e.UmidadeAtual:F1}% está na faixa adequada ({p.UmidadeIdeal:F0}% a {p.UmidadeMaxima:F0}%): a reserva do solo cobre a demanda do dia ({etc:F1} mm)."));
        }
        else if (necessidadeLiquida <= 0)
        {
            decisao = DecisaoIrrigacao.AdiarIrrigacao;
            prioridade = NivelPrioridade.Baixa;
            lamina = 0;
            justificativas.Add(T($"Há déficit de {deficit + etc:F1} mm, mas a chuva prevista de {e.ChuvaPrevista48hMm:F1} mm nas próximas 48h (efetiva: {chuvaEfetiva:F1} mm) deve cobri-lo."));
        }
        else
        {
            decisao = DecisaoIrrigacao.IrrigarHoje;
            prioridade = NivelPrioridade.Media;
            lamina = Limitar(necessidadeLiquida);
            justificativas.Add(T($"Umidade de {e.UmidadeAtual:F1}% abaixo do ideal de {p.UmidadeIdeal:F0}%: déficit do solo de {deficit:F1} mm mais a demanda da cultura de {etc:F1} mm."));
            if (chuvaEfetiva > 0)
                justificativas.Add(T($"Foram descontados {chuvaEfetiva:F1} mm de chuva efetiva prevista."));
        }

        if (lamina >= LaminaMaximaDiariaMm)
            justificativas.Add(T($"Lâmina limitada a {LaminaMaximaDiariaMm} mm/dia para evitar escoamento superficial; reavalie amanhã."));

        var volume = lamina * LitrosPorMmPorHectare * e.AreaHectares;
        var convencional = p.LaminaConvencionalMmDia * LitrosPorMmPorHectare * e.AreaHectares;
        var economia = convencional - volume;

        return new ResultadoIrrigacao(
            decisao,
            prioridade,
            Math.Round(lamina, 1),
            Math.Round(volume, 0),
            Math.Round(etc, 1),
            Math.Round(chuvaEfetiva, 1),
            Math.Round(deficit, 1),
            Math.Round(convencional, 0),
            Math.Round(economia, 0),
            convencional > 0 ? Math.Round(economia / convencional * 100, 1) : 0,
            justificativas);
    }

    private static double Limitar(double laminaMm) => Math.Clamp(laminaMm, 0, LaminaMaximaDiariaMm);
}
