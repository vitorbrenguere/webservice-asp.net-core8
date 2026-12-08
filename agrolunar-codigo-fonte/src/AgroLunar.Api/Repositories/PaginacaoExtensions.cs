using AgroLunar.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AgroLunar.Api.Repositories;

public static class PaginacaoExtensions
{
    /// <summary>
    /// Pagina no banco: um COUNT e um SELECT com OFFSET/FETCH. Só a página
    /// pedida sai do banco, nunca a tabela inteira.
    /// A consulta de entrada precisa vir com ordenação estável (ex.: ThenBy(Id)).
    /// </summary>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query, int pagina, int tamanhoPagina, CancellationToken ct = default)
    {
        var total = await query.CountAsync(ct);
        var itens = total == 0
            ? new List<T>()
            : await query.Skip((pagina - 1) * tamanhoPagina).Take(tamanhoPagina).ToListAsync(ct);

        return new PagedResult<T>(itens, pagina, tamanhoPagina, total);
    }
}
