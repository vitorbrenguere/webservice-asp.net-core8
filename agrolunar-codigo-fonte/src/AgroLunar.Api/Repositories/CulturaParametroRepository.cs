using AgroLunar.Api.Data;
using AgroLunar.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgroLunar.Api.Repositories;

public interface ICulturaParametroRepository
{
    Task<IReadOnlyList<CulturaParametro>> ListarTodosAsync(CancellationToken ct = default);
}

public sealed class CulturaParametroRepository : ICulturaParametroRepository
{
    private readonly AgroLunarDbContext _db;

    public CulturaParametroRepository(AgroLunarDbContext db) => _db = db;

    public async Task<IReadOnlyList<CulturaParametro>> ListarTodosAsync(CancellationToken ct = default) =>
        await _db.CulturasParametros.AsNoTracking().OrderBy(c => c.Cultura).ToListAsync(ct);
}
