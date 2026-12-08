using AgroLunar.Api.Domain.Agronomia;
using AgroLunar.Api.Repositories;
using AgroLunar.Api.Security;
using AgroLunar.Api.ViewModels;

namespace AgroLunar.Api.Services;

public interface IPrevisaoService
{
    Task<PrevisaoTalhaoResponse> ObterAsync(int talhaoId, PrevisaoQuery query, CancellationToken ct = default);
}

public sealed class PrevisaoService : IPrevisaoService
{
    /// <summary>A partir de quantos mm o dia conta como "dia com chuva".</summary>
    private const double LimiarDiaChuvosoMm = 1.0;

    private readonly ITalhaoRepository _talhoes;
    private readonly IClimaTalhaoService _clima;
    private readonly IUsuarioAtual _usuarioAtual;
    private readonly TimeProvider _relogio;

    public PrevisaoService(ITalhaoRepository talhoes, IClimaTalhaoService clima, IUsuarioAtual usuarioAtual, TimeProvider relogio)
    {
        _talhoes = talhoes;
        _clima = clima;
        _usuarioAtual = usuarioAtual;
        _relogio = relogio;
    }

    public async Task<PrevisaoTalhaoResponse> ObterAsync(int talhaoId, PrevisaoQuery query, CancellationToken ct = default)
    {
        var talhao = await _talhoes.ObterAcessivelAsync(talhaoId, _usuarioAtual, ct);
        var clima = await _clima.ObterAsync(talhao, query.Dias, ct);
        var agora = _relogio.GetUtcNow().UtcDateTime;

        var chuvaTotal = clima.Dias.Sum(d => d.PrecipitacaoMm);
        var etTotal = clima.Dias.Sum(d => d.EvapotranspiracaoMm ?? 0);

        return new PrevisaoTalhaoResponse
        {
            TalhaoId = talhao.Id,
            NomeTalhao = talhao.Nome,
            Latitude = talhao.Latitude,
            Longitude = talhao.Longitude,
            Fonte = clima.Fonte,
            Observacao = clima.Observacao,
            GeradoEm = agora,
            FaseLunarAtual = FaseLunarResponse.De(CalendarioLunar.Calcular(agora)),
            Resumo = new ResumoPrevisaoResponse
            {
                ChuvaTotalMm = Math.Round(chuvaTotal, 1),
                DiasComChuva = clima.Dias.Count(d => d.PrecipitacaoMm >= LimiarDiaChuvosoMm),
                EvapotranspiracaoTotalMm = Math.Round(etTotal, 1),
                BalancoHidricoMm = Math.Round(chuvaTotal - etTotal, 1)
            },
            Dias = clima.Dias.Select(d => new PrevisaoDiaResponse
            {
                Data = d.Data,
                TemperaturaMaxima = d.TemperaturaMaxima,
                TemperaturaMinima = d.TemperaturaMinima,
                TemperaturaMedia = d.TemperaturaMedia,
                PrecipitacaoMm = d.PrecipitacaoMm,
                ProbabilidadeChuva = d.ProbabilidadeChuva,
                EvapotranspiracaoMm = d.EvapotranspiracaoMm,
                FaseLunar = CalendarioLunar.Calcular(d.Data).Nome
            }).ToList()
        };
    }
}
