using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.DTOs;

namespace AgroLunar.Api.Repositories;

public interface ITalhaoRepository
{
    Task<PagedResult<Talhao>> ListarAsync(TalhaoFiltro filtro, CancellationToken ct = default);

    /// <summary>Busca somente leitura (AsNoTracking).</summary>
    Task<Talhao?> ObterPorIdAsync(int id, CancellationToken ct = default);

    /// <summary>Busca com rastreamento de mudanças, para atualizar ou remover.</summary>
    Task<Talhao?> ObterParaAlteracaoAsync(int id, CancellationToken ct = default);

    Task<bool> ExisteAsync(int id, int? proprietarioId, CancellationToken ct = default);

    /// <summary>Regra: o mesmo dono não pode ter dois talhões com o mesmo nome.</summary>
    Task<bool> NomeExisteAsync(int proprietarioId, string nome, int? ignorarId = null, CancellationToken ct = default);

    Task AdicionarAsync(Talhao talhao, CancellationToken ct = default);
    void Remover(Talhao talhao);
    Task SalvarAlteracoesAsync(CancellationToken ct = default);
}
