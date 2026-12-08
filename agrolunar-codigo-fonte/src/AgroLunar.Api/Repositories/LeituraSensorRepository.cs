using AgroLunar.Api.Data;
using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AgroLunar.Api.Repositories;

public sealed class LeituraSensorRepository : ILeituraSensorRepository
{
    private readonly AgroLunarDbContext _db;

    public LeituraSensorRepository(AgroLunarDbContext db) => _db = db;

    public Task<PagedResult<LeituraSensor>> ListarAsync(LeituraFiltro filtro, CancellationToken ct = default)
    {
        // Filtro e ordenação usam o índice composto (TalhaoId, DataHora).
        var query = _db.LeiturasSensores.AsNoTracking().Where(l => l.TalhaoId == filtro.TalhaoId);

        if (filtro.De is { } de)
            query = query.Where(l => l.DataHora >= de);

        if (filtro.Ate is { } ate)
            query = query.Where(l => l.DataHora <= ate);

        return query
            .OrderByDescending(l => l.DataHora).ThenByDescending(l => l.Id)
            .ToPagedResultAsync(filtro.Pagina, filtro.TamanhoPagina, ct);
    }

    public Task<LeituraSensor?> ObterPorIdAsync(int talhaoId, long id, CancellationToken ct = default) =>
        _db.LeiturasSensores.AsNoTracking().FirstOrDefaultAsync(l => l.Id == id && l.TalhaoId == talhaoId, ct);

    public async Task<IReadOnlyList<LeituraSensor>> ObterUltimasAsync(int talhaoId, int quantidade, CancellationToken ct = default) =>
        await _db.LeiturasSensores.AsNoTracking()
            .Where(l => l.TalhaoId == talhaoId)
            .OrderByDescending(l => l.DataHora).ThenByDescending(l => l.Id)
            .Take(quantidade)
            .ToListAsync(ct);

    public async Task AdicionarAsync(LeituraSensor leitura, CancellationToken ct = default) =>
        await _db.LeiturasSensores.AddAsync(leitura, ct);

    public Task SalvarAlteracoesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
