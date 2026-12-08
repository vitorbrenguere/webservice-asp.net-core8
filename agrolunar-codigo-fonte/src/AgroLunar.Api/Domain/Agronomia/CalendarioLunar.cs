namespace AgroLunar.Api.Domain.Agronomia;

/// <summary>Fase astronômica da Lua, em 8 posições.</summary>
public enum FaseLunar
{
    LuaNova,
    LuaCrescente,
    QuartoCrescente,
    CrescenteGibosa,
    LuaCheia,
    MinguanteGibosa,
    QuartoMinguante,
    LuaMinguante
}

/// <summary>As 4 fases do calendário agrícola tradicional brasileiro (cada uma dura cerca de 7,4 dias).</summary>
public enum FaseLunarTradicional
{
    Nova,
    Crescente,
    Cheia,
    Minguante
}

public sealed record InfoLunar(
    DateTime Momento,
    FaseLunar Fase,
    string Nome,
    FaseLunarTradicional FaseTradicional,
    double IdadeDias,
    double IluminacaoPercentual,
    DateOnly ProximaLuaNova,
    DateOnly ProximaLuaCheia,
    string ManejoTradicional);

/// <summary>
/// Cálculo determinístico da fase lunar, sem dependência externa. Usa o mês sinódico médio
/// (29,530588853 dias) a partir de uma lua nova de referência (06/01/2000 18:14 UTC).
/// A precisão é de cerca de ±1 dia, suficiente para o calendário de manejo.
/// É um dado de contexto (conhecimento tradicional): não altera o cálculo técnico de irrigação.
/// </summary>
public static class CalendarioLunar
{
    public const double MesSinodicoDias = 29.530588853;
    private static readonly DateTime LuaNovaReferencia = new(2000, 1, 6, 18, 14, 0, DateTimeKind.Utc);

    public const string Aviso =
        "Calendário lunar baseado em conhecimento tradicional; não altera o cálculo técnico de irrigação.";

    private static readonly Dictionary<FaseLunar, string> Nomes = new()
    {
        [FaseLunar.LuaNova] = "Lua Nova",
        [FaseLunar.LuaCrescente] = "Lua Crescente",
        [FaseLunar.QuartoCrescente] = "Quarto Crescente",
        [FaseLunar.CrescenteGibosa] = "Crescente Gibosa",
        [FaseLunar.LuaCheia] = "Lua Cheia",
        [FaseLunar.MinguanteGibosa] = "Minguante Gibosa",
        [FaseLunar.QuartoMinguante] = "Quarto Minguante",
        [FaseLunar.LuaMinguante] = "Lua Minguante"
    };

    private static readonly Dictionary<FaseLunarTradicional, string> Manejo = new()
    {
        [FaseLunarTradicional.Nova] =
            "Tradicionalmente indicada para preparo do solo, capina e controle de pragas; evita-se o plantio.",
        [FaseLunarTradicional.Crescente] =
            "Tradicionalmente indicada para plantio de culturas que frutificam acima do solo (grãos, hortaliças de fruto) e enxertia.",
        [FaseLunarTradicional.Cheia] =
            "Tradicionalmente associada à maior seiva na parte aérea: colheita de frutos e folhosas.",
        [FaseLunarTradicional.Minguante] =
            "Tradicionalmente indicada para plantio de raízes e tubérculos, poda e colheita de grãos para armazenagem."
    };

    public static InfoLunar Calcular(DateTime momento)
    {
        var utc = momento.Kind == DateTimeKind.Utc ? momento : DateTime.SpecifyKind(momento, DateTimeKind.Utc);
        var idade = Modulo((utc - LuaNovaReferencia).TotalDays, MesSinodicoDias);
        var fracao = idade / MesSinodicoDias;

        // 8 fases centradas nos eventos (a Lua Nova vai de -1/16 a +1/16 do ciclo).
        var fase = (FaseLunar)((int)Math.Floor(fracao * 8 + 0.5) % 8);

        // 4 fases tradicionais começando em cada evento principal (nova, quarto crescente, cheia, quarto minguante).
        var tradicional = (FaseLunarTradicional)Math.Min(3, (int)Math.Floor(fracao * 4));

        var iluminacao = (1 - Math.Cos(2 * Math.PI * fracao)) / 2 * 100;
        var diasAteNova = MesSinodicoDias - idade;
        var diasAteCheia = idade < MesSinodicoDias / 2 ? MesSinodicoDias / 2 - idade : 1.5 * MesSinodicoDias - idade;

        return new InfoLunar(
            utc,
            fase,
            Nomes[fase],
            tradicional,
            Math.Round(idade, 1),
            Math.Round(iluminacao, 1),
            DateOnly.FromDateTime(utc.AddDays(diasAteNova)),
            DateOnly.FromDateTime(utc.AddDays(diasAteCheia)),
            Manejo[tradicional]);
    }

    /// <summary>Fase ao meio-dia UTC da data, para representar o dia inteiro.</summary>
    public static InfoLunar Calcular(DateOnly data) => Calcular(data.ToDateTime(new TimeOnly(12, 0), DateTimeKind.Utc));

    private static double Modulo(double valor, double divisor) => ((valor % divisor) + divisor) % divisor;
}
