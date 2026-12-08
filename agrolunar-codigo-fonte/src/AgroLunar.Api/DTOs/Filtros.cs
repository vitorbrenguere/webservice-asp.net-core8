namespace AgroLunar.Api.DTOs;

/// <summary>Critérios de busca de talhões já validados, enviados do Service para o Repository.</summary>
public sealed record TalhaoFiltro(
    int Pagina,
    int TamanhoPagina,
    string? Cultura = null,
    string? Busca = null,
    int? ProprietarioId = null);

/// <summary>Critérios de busca de leituras de um talhão.</summary>
public sealed record LeituraFiltro(
    int TalhaoId,
    int Pagina,
    int TamanhoPagina,
    DateTime? De = null,
    DateTime? Ate = null);
