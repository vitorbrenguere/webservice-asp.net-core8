using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.DTOs;

namespace AgroLunar.Api.Repositories;

public interface ILeituraSensorRepository
{
    Task<PagedResult<LeituraSensor>> ListarAsync(LeituraFiltro filtro, CancellationToken ct = default);
    Task<LeituraSensor?> ObterPorIdAsync(int talhaoId, long id, CancellationToken ct = default);

    /// <summary>As N leituras mais recentes do talhão (mais nova primeiro).</summary>
    Task<IReadOnlyList<LeituraSensor>> ObterUltimasAsync(int talhaoId, int quantidade, CancellationToken ct = default);
    Task AdicionarAsync(LeituraSensor leitura, CancellationToken ct = default);
    Task SalvarAlteracoesAsync(CancellationToken ct = default);
}
