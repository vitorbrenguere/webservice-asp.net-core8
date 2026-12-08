using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.DTOs;

namespace AgroLunar.Api.Repositories;

public interface ILeituraSensorRepository
{
    Task<PagedResult<LeituraSensor>> ListarAsync(LeituraFiltro filtro, CancellationToken ct = default);
    Task<LeituraSensor?> ObterPorIdAsync(int talhaoId, long id, CancellationToken ct = default);
    Task AdicionarAsync(LeituraSensor leitura, CancellationToken ct = default);
    Task SalvarAlteracoesAsync(CancellationToken ct = default);
}
