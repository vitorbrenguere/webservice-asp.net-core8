using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.Domain.Exceptions;
using AgroLunar.Api.DTOs;
using AgroLunar.Api.Repositories;
using AgroLunar.Api.Security;
using AgroLunar.Api.ViewModels;

namespace AgroLunar.Api.Services;

public interface ITalhaoService
{
    Task<PagedResponse<TalhaoResponse>> ListarAsync(TalhaoListarQuery query, CancellationToken ct = default);
    Task<TalhaoResponse> ObterAsync(int id, CancellationToken ct = default);
    Task<TalhaoResponse> CriarAsync(TalhaoRequest request, CancellationToken ct = default);
    Task<TalhaoResponse> AtualizarAsync(int id, TalhaoRequest request, CancellationToken ct = default);
    Task RemoverAsync(int id, CancellationToken ct = default);
}

public sealed class TalhaoService : ITalhaoService
{
    private readonly ITalhaoRepository _talhoes;
    private readonly IUsuarioRepository _usuarios;
    private readonly IAlertaRepository _alertas;
    private readonly IUsuarioAtual _usuarioAtual;
    private readonly TimeProvider _relogio;

    public TalhaoService(ITalhaoRepository talhoes, IUsuarioRepository usuarios, IAlertaRepository alertas,
        IUsuarioAtual usuarioAtual, TimeProvider relogio)
    {
        _talhoes = talhoes;
        _usuarios = usuarios;
        _alertas = alertas;
        _usuarioAtual = usuarioAtual;
        _relogio = relogio;
    }

    public async Task<PagedResponse<TalhaoResponse>> ListarAsync(TalhaoListarQuery query, CancellationToken ct = default)
    {
        var filtro = new TalhaoFiltro(
            query.Pagina,
            query.TamanhoPagina,
            query.Cultura?.Trim(),
            query.Busca?.Trim(),
            ProprietarioId: FiltroDeProprietario());

        var pagina = await _talhoes.ListarAsync(filtro, ct);
        return PagedResponse<TalhaoResponse>.De(pagina.Mapear(t => t.ParaResponse()));
    }

    public async Task<TalhaoResponse> ObterAsync(int id, CancellationToken ct = default)
    {
        var talhao = GarantirAcesso(await _talhoes.ObterPorIdAsync(id, ct), id);
        return talhao.ParaResponse();
    }

    public async Task<TalhaoResponse> CriarAsync(TalhaoRequest request, CancellationToken ct = default)
    {
        var proprietarioId = await ResolverProprietarioAsync(request.ProprietarioId, ct);
        await GarantirNomeUnicoAsync(proprietarioId, request.Nome, ignorarId: null, ct);

        var talhao = new Talhao { ProprietarioId = proprietarioId, CriadoEm = _relogio.GetUtcNow().UtcDateTime };
        AplicarDados(talhao, request);

        await _talhoes.AdicionarAsync(talhao, ct);
        await _talhoes.SalvarAlteracoesAsync(ct);
        return talhao.ParaResponse();
    }

    public async Task<TalhaoResponse> AtualizarAsync(int id, TalhaoRequest request, CancellationToken ct = default)
    {
        var talhao = GarantirAcesso(await _talhoes.ObterParaAlteracaoAsync(id, ct), id);

        var proprietarioId = request.ProprietarioId is null
            ? talhao.ProprietarioId
            : await ResolverProprietarioAsync(request.ProprietarioId, ct);

        await GarantirNomeUnicoAsync(proprietarioId, request.Nome, ignorarId: id, ct);

        talhao.ProprietarioId = proprietarioId;
        AplicarDados(talhao, request);

        await _talhoes.SalvarAlteracoesAsync(ct);
        return talhao.ParaResponse();
    }

    public async Task RemoverAsync(int id, CancellationToken ct = default)
    {
        var talhao = GarantirAcesso(await _talhoes.ObterParaAlteracaoAsync(id, ct), id);

        // Alertas primeiro (referenciam leituras com NO ACTION); depois o talhão, cujas leituras
        // saem em cascata. Tudo no mesmo SaveChanges, ou seja, numa única transação.
        await _alertas.RemoverDoTalhaoAsync(talhao.Id, ct);
        _talhoes.Remover(talhao);
        await _talhoes.SalvarAlteracoesAsync(ct);
    }

    /// <summary>Produtor só enxerga os próprios talhões; Admin e Agrônomo enxergam todos.</summary>
    private int? FiltroDeProprietario() => _usuarioAtual.PodeVerTodosOsTalhoes ? null : _usuarioAtual.Id;

    /// <summary>
    /// Talhão de outro produtor retorna 404, não 403: assim não se revela que o id existe
    /// (evita enumeração de recursos).
    /// </summary>
    private Talhao GarantirAcesso(Talhao? talhao, int id)
    {
        if (talhao is null || (!_usuarioAtual.PodeVerTodosOsTalhoes && talhao.ProprietarioId != _usuarioAtual.Id))
            throw new RecursoNaoEncontradoException("Talhão", id);
        return talhao;
    }

    private async Task GarantirNomeUnicoAsync(int proprietarioId, string nome, int? ignorarId, CancellationToken ct)
    {
        if (await _talhoes.NomeExisteAsync(proprietarioId, nome.Trim(), ignorarId, ct))
            throw new ConflitoException($"O proprietário já possui um talhão chamado '{nome.Trim()}'.");
    }

    private async Task<int> ResolverProprietarioAsync(int? proprietarioSolicitado, CancellationToken ct)
    {
        if (proprietarioSolicitado is null || proprietarioSolicitado == _usuarioAtual.Id)
            return _usuarioAtual.Id;

        if (!_usuarioAtual.PodeVerTodosOsTalhoes)
            throw new AcessoNegadoException("Produtores só podem gerenciar talhões próprios.");

        _ = await _usuarios.ObterPorIdAsync(proprietarioSolicitado.Value, ct)
            ?? throw new RegraNegocioException($"Proprietário {proprietarioSolicitado} não existe.");

        return proprietarioSolicitado.Value;
    }

    private static void AplicarDados(Talhao talhao, TalhaoRequest request)
    {
        talhao.Nome = request.Nome.Trim();
        talhao.Cultura = request.Cultura.Trim();
        talhao.AreaHectares = request.AreaHectares;
        talhao.Latitude = request.Latitude;
        talhao.Longitude = request.Longitude;
        talhao.TipoSolo = string.IsNullOrWhiteSpace(request.TipoSolo) ? null : request.TipoSolo.Trim();
    }
}
