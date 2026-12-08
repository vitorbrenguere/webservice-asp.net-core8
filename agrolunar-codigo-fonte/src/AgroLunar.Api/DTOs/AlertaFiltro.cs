using AgroLunar.Api.Domain.Enums;

namespace AgroLunar.Api.DTOs;

public sealed record AlertaFiltro(
    int Pagina,
    int TamanhoPagina,
    int? ProprietarioId = null,
    int? TalhaoId = null,
    TipoAlerta? Tipo = null,
    NivelPrioridade? Severidade = null,
    bool? Resolvido = null);

public sealed record ResumoAlertas(
    int TotalAbertos,
    int TalhoesAfetados,
    IReadOnlyDictionary<NivelPrioridade, int> PorSeveridade,
    IReadOnlyDictionary<TipoAlerta, int> PorTipo);
