using System.ComponentModel.DataAnnotations;
using AgroLunar.Api.DTOs;

namespace AgroLunar.Api.ViewModels;

/// <summary>Parâmetros de paginação aceitos via query string (?pagina=1&amp;tamanhoPagina=20).</summary>
public class PaginacaoQuery
{
    public const int TamanhoMaximo = 100;

    [Range(1, int.MaxValue, ErrorMessage = "A página deve ser maior ou igual a 1.")]
    public int Pagina { get; init; } = 1;

    /// <summary>Itens por página (1 a 100). O teto protege o banco contra consultas gigantes.</summary>
    [Range(1, TamanhoMaximo, ErrorMessage = "O tamanho da página deve estar entre 1 e 100.")]
    public int TamanhoPagina { get; init; } = 20;
}

/// <summary>Envelope padrão das respostas de listagem paginada.</summary>
public sealed class PagedResponse<T>
{
    public required IReadOnlyList<T> Itens { get; init; }
    public int Pagina { get; init; }
    public int TamanhoPagina { get; init; }
    public int TotalItens { get; init; }
    public int TotalPaginas { get; init; }
    public bool TemPaginaAnterior => Pagina > 1;
    public bool TemProximaPagina => Pagina < TotalPaginas;

    public static PagedResponse<T> De(PagedResult<T> resultado) => new()
    {
        Itens = resultado.Itens,
        Pagina = resultado.Pagina,
        TamanhoPagina = resultado.TamanhoPagina,
        TotalItens = resultado.TotalItens,
        TotalPaginas = resultado.TotalPaginas
    };
}
