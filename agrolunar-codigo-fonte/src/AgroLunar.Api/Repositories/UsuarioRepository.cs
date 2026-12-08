using AgroLunar.Api.Data;
using AgroLunar.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AgroLunar.Api.Repositories;

public sealed class UsuarioRepository : IUsuarioRepository
{
    private readonly AgroLunarDbContext _db;

    public UsuarioRepository(AgroLunarDbContext db) => _db = db;

    public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct = default) =>
        _db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<Usuario?> ObterPorIdAsync(int id, CancellationToken ct = default) =>
        _db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<bool> EmailExisteAsync(string email, CancellationToken ct = default) =>
        _db.Usuarios.AnyAsync(u => u.Email == email, ct);

    public async Task AdicionarAsync(Usuario usuario, CancellationToken ct = default) =>
        await _db.Usuarios.AddAsync(usuario, ct);

    public Task SalvarAlteracoesAsync(CancellationToken ct = default) => _db.SaveChangesAsync(ct);
}
