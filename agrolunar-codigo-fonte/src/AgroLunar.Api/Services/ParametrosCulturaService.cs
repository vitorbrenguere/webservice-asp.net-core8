using System.Globalization;
using System.Text;
using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.Repositories;
using Microsoft.Extensions.Caching.Memory;

namespace AgroLunar.Api.Services;

public interface IParametrosCulturaService
{
    /// <summary>Parâmetros da cultura (busca sem diferenciar maiúsculas nem acentos) ou os genéricos.</summary>
    Task<(CulturaParametro Parametros, bool Generico)> ObterAsync(string cultura, CancellationToken ct = default);

    Task<IReadOnlyDictionary<string, CulturaParametro>> ObterTodosAsync(CancellationToken ct = default);
}

/// <summary>
/// A tabela de parâmetros é pequena e quase estática, então fica em cache em memória:
/// relatórios com muitos talhões não fazem uma consulta por cultura.
/// </summary>
public sealed class ParametrosCulturaService : IParametrosCulturaService
{
    private const string ChaveCache = "culturas:parametros";
    private static readonly TimeSpan Duracao = TimeSpan.FromMinutes(10);

    private readonly ICulturaParametroRepository _repositorio;
    private readonly IMemoryCache _cache;

    public ParametrosCulturaService(ICulturaParametroRepository repositorio, IMemoryCache cache)
    {
        _repositorio = repositorio;
        _cache = cache;
    }

    public async Task<(CulturaParametro Parametros, bool Generico)> ObterAsync(string cultura, CancellationToken ct = default)
    {
        var todos = await ObterTodosAsync(ct);
        return todos.TryGetValue(Normalizar(cultura), out var parametros)
            ? (parametros, false)
            : (CulturaParametro.Generico, true);
    }

    public async Task<IReadOnlyDictionary<string, CulturaParametro>> ObterTodosAsync(CancellationToken ct = default)
    {
        if (_cache.TryGetValue(ChaveCache, out IReadOnlyDictionary<string, CulturaParametro>? emCache) && emCache is not null)
            return emCache;

        var lista = await _repositorio.ListarTodosAsync(ct);
        var dicionario = lista.ToDictionary(c => Normalizar(c.Cultura));
        _cache.Set(ChaveCache, (IReadOnlyDictionary<string, CulturaParametro>)dicionario, Duracao);
        return dicionario;
    }

    /// <summary>"Café", "cafe" e " CAFÉ " viram a mesma chave.</summary>
    public static string Normalizar(string texto)
    {
        var decomposto = texto.Trim().ToUpperInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposto.Length);
        foreach (var c in decomposto)
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                sb.Append(c);
        return sb.ToString();
    }
}
