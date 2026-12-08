using AgroLunar.Api.Data;
using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AgroLunar.Api.Repositories;

public sealed class TalhaoRepository : ITalhaoRepository
{
    private readonly AgroLunarDbContext _db;

    public TalhaoRepository(AgroLunarDbContext db) => _db = db;

    public Task<PagedResult<Talhao>> ListarAsync(TalhaoFiltro filtro, CancellationToken ct = default)
    {
        // AsNoTracking: listagem é só leitura, então o EF não precisa criar snapshots de mudança.
        var query = _db.Talhoes.AsNoTracking();

        if (filtro.ProprietarioId is { } proprietarioId)
            query = query.Where(t => t.ProprietarioId == proprietarioId);

        if (!string.IsNullOrWhiteSpace(filtro.Cultura))
            query = query.Where(t => t.Cultura == filtro.Cultura);

        if (!string.IsNullOrWhiteSpace(filtro.Busca))
            query = query.Where(t => EF.Functions.Like(t.Nome, $"%{filtro.Busca}%"));

        return query
            .OrderBy(t => t.Nome).ThenBy(t => t.Id)
            .ToPagedResultAsync(filtro.Pagina, filtro.TamanhoPagina, ct);
    }

    public Task<Talhao?> ObterPorIdAsync(int id, CancellationToken ct = default) =>
        _db.Talhoes.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task<Talhao?> ObterParaAlteracaoAsync(int id, CancellationToken ct = default) =>
        _db.Talhoes.FirstOrDefaultAsync(t => t.Id == id, ct);

    public Task<bool> ExisteAsync(int id, int? proprietarioId, CancellationToken ct = default) =>
        _db.Talhoes.AnyAsync(t => t.Id == id && (proprietarioId == null || t.ProprietarioId == proprietarioId), ct);

    public Task<bool> NomeExisteAsync(int proprietarioId, string nome, int? ignorarId = null, CancellationToken ct = default) =>
        _db.Talhoes.AnyAsync(t => t.ProprietarioId == proprietarioId && t.Nome == nome && (ignorarId == null || t.Id != ignorarId), ct);

    public async Task AdicionarAsync(Talhao talhao, CancellationToken ct = default) =>
        await _db.Talhoes.AddAsync(talhao, ct);

    public void Remover(Talhao talhao) => _db.Talhoes.Remove(talhao);

    public Task SalvarAlteracoesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
