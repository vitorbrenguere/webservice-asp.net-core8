using AgroLunar.Api.Data;
using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.Domain.Enums;
using AgroLunar.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace AgroLunar.Api.Repositories;

public interface IAlertaRepository
{
    Task<PagedResult<Alerta>> ListarAsync(AlertaFiltro filtro, CancellationToken ct = default);
    Task<Alerta?> ObterPorIdAsync(long id, bool rastrear = false, CancellationToken ct = default);

    /// <summary>Tipos com alerta aberto no talhão (base da deduplicação).</summary>
    Task<HashSet<TipoAlerta>> TiposAbertosAsync(int talhaoId, CancellationToken ct = default);

    Task<ResumoAlertas> ResumirAbertosAsync(int? proprietarioId, CancellationToken ct = default);

    /// <summary>Adiciona à unidade de trabalho atual; é gravado junto com a leitura no próximo SaveChanges.</summary>
    void Adicionar(Alerta alerta);

    Task SalvarAlteracoesAsync(CancellationToken ct = default);
}

public sealed class AlertaRepository : IAlertaRepository
{
    private readonly AgroLunarDbContext _db;

    public AlertaRepository(AgroLunarDbContext db) => _db = db;

    public Task<PagedResult<Alerta>> ListarAsync(AlertaFiltro filtro, CancellationToken ct = default)
    {
        var query = _db.Alertas.AsNoTracking().Include(a => a.Talhao).AsQueryable();

        if (filtro.ProprietarioId is { } proprietarioId)
            query = query.Where(a => a.Talhao!.ProprietarioId == proprietarioId);
        if (filtro.TalhaoId is { } talhaoId)
            query = query.Where(a => a.TalhaoId == talhaoId);
        if (filtro.Tipo is { } tipo)
            query = query.Where(a => a.Tipo == tipo);
        if (filtro.Severidade is { } severidade)
            query = query.Where(a => a.Severidade == severidade);
        if (filtro.Resolvido is { } resolvido)
            query = query.Where(a => a.Resolvido == resolvido);

        // Abertos primeiro, depois os mais graves e os mais recentes.
        return query
            .OrderBy(a => a.Resolvido)
            .ThenByDescending(a => a.Severidade)
            .ThenByDescending(a => a.CriadoEm)
            .ThenByDescending(a => a.Id)
            .ToPagedResultAsync(filtro.Pagina, filtro.TamanhoPagina, ct);
    }

    public Task<Alerta?> ObterPorIdAsync(long id, bool rastrear = false, CancellationToken ct = default)
    {
        var query = _db.Alertas.Include(a => a.Talhao).AsQueryable();
        if (!rastrear)
            query = query.AsNoTracking();
        return query.FirstOrDefaultAsync(a => a.Id == id, ct);
    }

    public async Task<HashSet<TipoAlerta>> TiposAbertosAsync(int talhaoId, CancellationToken ct = default) =>
        (await _db.Alertas
            .Where(a => a.TalhaoId == talhaoId && !a.Resolvido)
            .Select(a => a.Tipo)
            .Distinct()
            .ToListAsync(ct))
        .ToHashSet();

    public async Task<ResumoAlertas> ResumirAbertosAsync(int? proprietarioId, CancellationToken ct = default)
    {
        var abertos = _db.Alertas.AsNoTracking().Where(a => !a.Resolvido);
        if (proprietarioId is not null)
            abertos = abertos.Where(a => a.Talhao!.ProprietarioId == proprietarioId);

        // Agregações executadas no banco (GROUP BY): só os totais trafegam.
        var porSeveridade = await abertos.GroupBy(a => a.Severidade)
            .Select(g => new { g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Total, ct);

        var porTipo = await abertos.GroupBy(a => a.Tipo)
            .Select(g => new { g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Total, ct);

        var talhoesAfetados = await abertos.Select(a => a.TalhaoId).Distinct().CountAsync(ct);

        return new ResumoAlertas(porSeveridade.Values.Sum(), talhoesAfetados, porSeveridade, porTipo);
    }

    public void Adicionar(Alerta alerta) => _db.Alertas.Add(alerta);

    public Task SalvarAlteracoesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
