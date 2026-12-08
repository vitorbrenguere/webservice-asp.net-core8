namespace AgroLunar.Api.DTOs;

/// <summary>Página de resultados devolvida pela camada de repositório (uso interno).</summary>
public sealed record PagedResult<T>(IReadOnlyList<T> Itens, int Pagina, int TamanhoPagina, int TotalItens)
{
    public int TotalPaginas => TotalItens == 0 ? 0 : (int)Math.Ceiling(TotalItens / (double)TamanhoPagina);

    public PagedResult<TDestino> Mapear<TDestino>(Func<T, TDestino> mapeador) =>
        new(Itens.Select(mapeador).ToList(), Pagina, TamanhoPagina, TotalItens);
}
