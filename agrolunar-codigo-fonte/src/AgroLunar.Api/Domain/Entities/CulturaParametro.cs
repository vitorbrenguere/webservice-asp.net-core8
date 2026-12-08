namespace AgroLunar.Api.Domain.Entities;

/// <summary>
/// Parâmetros agronômicos de referência por cultura, usados na recomendação de irrigação,
/// nos alertas e no relatório ESG. Valores simplificados para fins de demonstração.
/// </summary>
public class CulturaParametro
{
    public int Id { get; set; }
    public string Cultura { get; set; } = string.Empty;

    /// <summary>Umidade do solo (%) abaixo da qual a planta entra em estresse hídrico.</summary>
    public double UmidadeMinima { get; set; }

    /// <summary>Umidade do solo (%) alvo do manejo.</summary>
    public double UmidadeIdeal { get; set; }

    /// <summary>Umidade do solo (%) acima da qual há encharcamento e perda por drenagem.</summary>
    public double UmidadeMaxima { get; set; }

    /// <summary>Temperatura do ar (°C) acima da qual há estresse térmico.</summary>
    public double TemperaturaMaxima { get; set; }

    /// <summary>Coeficiente de cultura (Kc): ETc = ET0 × Kc.</summary>
    public double CoeficienteCultura { get; set; }

    /// <summary>Profundidade efetiva das raízes (mm), que converte % de umidade em lâmina de água.</summary>
    public double ProfundidadeRaizMm { get; set; }

    /// <summary>Lâmina aplicada por dia na irrigação convencional, por calendário fixo (mm/dia). É a base de comparação ESG.</summary>
    public double LaminaConvencionalMmDia { get; set; }

    /// <summary>Parâmetros usados quando a cultura do talhão não está cadastrada.</summary>
    public static CulturaParametro Generico => new()
    {
        Id = 0,
        Cultura = "Genérica",
        UmidadeMinima = 25,
        UmidadeIdeal = 35,
        UmidadeMaxima = 45,
        TemperaturaMaxima = 35,
        CoeficienteCultura = 1.0,
        ProfundidadeRaizMm = 300,
        LaminaConvencionalMmDia = 5.5
    };
}
