using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.Domain.Exceptions;
using AgroLunar.Api.Repositories;
using AgroLunar.Api.Security;

namespace AgroLunar.Api.Services;

public static class TalhaoAcessoExtensions
{
    /// <summary>
    /// Carrega um talhão (somente leitura) aplicando a regra de visibilidade.
    /// Inexistente ou de outro produtor gera 404 (não revela que o id existe).
    /// </summary>
    public static async Task<Talhao> ObterAcessivelAsync(this ITalhaoRepository talhoes, int id, IUsuarioAtual usuario, CancellationToken ct)
    {
        var talhao = await talhoes.ObterPorIdAsync(id, ct);
        if (talhao is null || !usuario.PodeAcessar(talhao))
            throw new RecursoNaoEncontradoException("Talhão", id);
        return talhao;
    }
}
