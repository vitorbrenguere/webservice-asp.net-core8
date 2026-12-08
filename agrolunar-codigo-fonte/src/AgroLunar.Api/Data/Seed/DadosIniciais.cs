using AgroLunar.Api.Domain.Agronomia;
using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.Domain.Enums;

namespace AgroLunar.Api.Data.Seed;

/// <summary>
/// Dados de demonstração inseridos pela migration (HasData). Todos os valores são
/// determinísticos (datas fixas, hashes pré-calculados) para que o EF Core não gere
/// migrations novas a cada build.
/// Senhas: admin@agrolunar.com / Admin@123, agronomo@agrolunar.com / Agro@123,
/// produtor@agrolunar.com / Produtor@123.
/// </summary>
public static class DadosIniciais
{
    private static readonly DateTime DataBase = new(2026, 10, 1, 0, 0, 0, DateTimeKind.Utc);

    public static readonly Usuario[] Usuarios =
    {
        new()
        {
            Id = 1, Nome = "Administrador AgroLunar", Email = "admin@agrolunar.com", Papel = PapelUsuario.Admin, CriadoEm = DataBase,
            SenhaHash = "PBKDF2-SHA256$100000$0Sjf0dzQs9A8jCGCCLbLiQ==$lQq2njXOaRg/mOpIkRQD/t16h2x+pGcGRscNEEV5Iw0="
        },
        new()
        {
            Id = 2, Nome = "Ana Agrônoma", Email = "agronomo@agrolunar.com", Papel = PapelUsuario.Agronomo, CriadoEm = DataBase,
            SenhaHash = "PBKDF2-SHA256$100000$oGo3ZGKmhk9iNs5+iAod0Q==$e9vk3Taopjzzo9p0kTloAqsudb9OgI26+IX/HpBeNw0="
        },
        new()
        {
            Id = 3, Nome = "Pedro Produtor", Email = "produtor@agrolunar.com", Papel = PapelUsuario.Produtor, CriadoEm = DataBase,
            SenhaHash = "PBKDF2-SHA256$100000$Lnu8vO6AtKcBc2z2PZh2Rw==$DyaRnnaibB13CC26NvgO6/OKkcJbSA+a4iRlRKapzME="
        }
    };

    public static readonly Talhao[] Talhoes =
    {
        new() { Id = 1, Nome = "Talhão Norte", Cultura = "Soja", AreaHectares = 42.5, Latitude = -22.7253, Longitude = -47.6492, TipoSolo = "Latossolo Vermelho", ProprietarioId = 3, CriadoEm = DataBase },
        new() { Id = 2, Nome = "Talhão Sul", Cultura = "Milho", AreaHectares = 31.0, Latitude = -22.7391, Longitude = -47.6510, TipoSolo = "Argissolo", ProprietarioId = 3, CriadoEm = DataBase },
        new() { Id = 3, Nome = "Talhão Encosta", Cultura = "Café", AreaHectares = 18.2, Latitude = -21.2101, Longitude = -45.0012, TipoSolo = "Latossolo Amarelo", ProprietarioId = 1, CriadoEm = DataBase }
    };

    /// <summary>30 dias de leituras diárias (12h UTC) para cada talhão, com variação suave e determinística.</summary>
    public static readonly LeituraSensor[] Leituras = GerarLeituras();

    /// <summary>
    /// Parâmetros de referência simplificados por cultura (umidade volumétrica do solo, Kc da FAO-56,
    /// profundidade efetiva de raízes e lâmina típica da irrigação convencional por calendário fixo).
    /// </summary>
    public static readonly CulturaParametro[] CulturasParametros =
    {
        new() { Id = 1, Cultura = "Soja",           UmidadeMinima = 25, UmidadeIdeal = 35, UmidadeMaxima = 45, TemperaturaMaxima = 35, CoeficienteCultura = 1.05, ProfundidadeRaizMm = 300, LaminaConvencionalMmDia = 6.0 },
        new() { Id = 2, Cultura = "Milho",          UmidadeMinima = 24, UmidadeIdeal = 34, UmidadeMaxima = 44, TemperaturaMaxima = 35, CoeficienteCultura = 1.15, ProfundidadeRaizMm = 400, LaminaConvencionalMmDia = 6.5 },
        new() { Id = 3, Cultura = "Café",           UmidadeMinima = 28, UmidadeIdeal = 38, UmidadeMaxima = 48, TemperaturaMaxima = 32, CoeficienteCultura = 0.95, ProfundidadeRaizMm = 400, LaminaConvencionalMmDia = 4.5 },
        new() { Id = 4, Cultura = "Feijão",         UmidadeMinima = 26, UmidadeIdeal = 36, UmidadeMaxima = 46, TemperaturaMaxima = 32, CoeficienteCultura = 1.05, ProfundidadeRaizMm = 250, LaminaConvencionalMmDia = 5.0 },
        new() { Id = 5, Cultura = "Cana-de-açúcar", UmidadeMinima = 22, UmidadeIdeal = 32, UmidadeMaxima = 42, TemperaturaMaxima = 38, CoeficienteCultura = 1.20, ProfundidadeRaizMm = 500, LaminaConvencionalMmDia = 6.0 },
        new() { Id = 6, Cultura = "Algodão",        UmidadeMinima = 23, UmidadeIdeal = 33, UmidadeMaxima = 43, TemperaturaMaxima = 36, CoeficienteCultura = 1.10, ProfundidadeRaizMm = 400, LaminaConvencionalMmDia = 5.5 }
    };

    private static LeituraSensor[] GerarLeituras()
    {
        const int dias = 30;
        var leituras = new List<LeituraSensor>(Talhoes.Length * dias);
        long id = 1;

        foreach (var talhao in Talhoes)
        {
            for (var dia = 0; dia < dias; dia++)
            {
                // Ondas senoidais com fase diferente por talhão: dados plausíveis sem aleatoriedade.
                var fase = talhao.Id * 1.7;
                var chuva = dia % 7 == talhao.Id ? 18.0 + talhao.Id * 2 : 0.0;
                var umidade = 32 + 10 * Math.Sin(dia / 4.0 + fase) + (chuva > 0 ? 8 : 0);
                var temperatura = 24 + 5 * Math.Sin(dia / 5.0 + fase / 2);

                // Manejo "inteligente" simulado: não irriga em dia de chuva, aplica lâmina maior só com solo seco.
                // 1 mm em 1 ha = 10.000 L.
                var laminaMm = chuva > 0 ? 0 : umidade < 28 ? 5.0 : 2.5;
                var irrigacao = laminaMm * 10_000 * talhao.AreaHectares;

                leituras.Add(new LeituraSensor
                {
                    Id = id++,
                    TalhaoId = talhao.Id,
                    DataHora = new DateTime(2026, 11, 1, 12, 0, 0, DateTimeKind.Utc).AddDays(dia),
                    UmidadeSolo = Math.Round(umidade, 1),
                    TemperaturaAr = Math.Round(temperatura, 1),
                    PrecipitacaoMm = Math.Round(chuva, 1),
                    ConsumoAguaLitros = Math.Round(irrigacao, 0)
                });
            }
        }

        return leituras.ToArray();
    }

    /// <summary>
    /// Alertas de demonstração gerados pelas mesmas <see cref="RegrasDeAlerta"/> da API, aplicadas
    /// em ordem cronológica às leituras do seed. Um alerta aberto não é duplicado; quando a condição
    /// desaparece numa leitura seguinte, ele aparece como resolvido pela agrônoma.
    /// Precisa ser declarado depois de <see cref="Leituras"/> e <see cref="CulturasParametros"/>
    /// (ordem de inicialização de campos estáticos).
    /// </summary>
    public static readonly Alerta[] Alertas = GerarAlertas();

    private static Alerta[] GerarAlertas()
    {
        const int agronomaId = 2;
        var alertas = new List<Alerta>();
        long id = 1;

        foreach (var talhao in Talhoes)
        {
            var parametros = CulturasParametros.Single(c => c.Cultura == talhao.Cultura);
            var abertos = new Dictionary<TipoAlerta, Alerta>();

            foreach (var leitura in Leituras.Where(l => l.TalhaoId == talhao.Id).OrderBy(l => l.DataHora))
            {
                var detectados = RegrasDeAlerta.Avaliar(leitura, talhao.AreaHectares, parametros);
                var tipos = detectados.Select(d => d.Tipo).ToHashSet();

                foreach (var tipo in abertos.Keys.Where(t => !tipos.Contains(t)).ToList())
                {
                    abertos[tipo].Resolver(agronomaId, leitura.DataHora.AddHours(2),
                        "Condição normalizada após ajuste de manejo (dado de demonstração).");
                    abertos.Remove(tipo);
                }

                foreach (var d in detectados.Where(d => !abertos.ContainsKey(d.Tipo)))
                {
                    var alerta = new Alerta
                    {
                        Id = id++,
                        TalhaoId = talhao.Id,
                        LeituraSensorId = leitura.Id,
                        Tipo = d.Tipo,
                        Severidade = d.Severidade,
                        Mensagem = d.Mensagem,
                        ValorMedido = d.ValorMedido,
                        ValorLimite = d.ValorLimite,
                        CriadoEm = leitura.DataHora
                    };
                    alertas.Add(alerta);
                    abertos[d.Tipo] = alerta;
                }
            }
        }

        return alertas.ToArray();
    }
}
