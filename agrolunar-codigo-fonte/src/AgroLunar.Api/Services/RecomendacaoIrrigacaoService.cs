using AgroLunar.Api.Domain.Agronomia;
using AgroLunar.Api.Domain.Exceptions;
using AgroLunar.Api.Repositories;
using AgroLunar.Api.Security;
using AgroLunar.Api.ViewModels;

namespace AgroLunar.Api.Services;

public interface IRecomendacaoIrrigacaoService
{
    Task<RecomendacaoIrrigacaoResponse> RecomendarAsync(int talhaoId, CancellationToken ct = default);
}

/// <summary>
/// Orquestra os dados (talhão, parâmetros da cultura, última leitura, previsão de chuva)
/// e delega a decisão ao <see cref="MotorIrrigacao"/>, que contém a regra pura.
/// </summary>
public sealed class RecomendacaoIrrigacaoService : IRecomendacaoIrrigacaoService
{
    private static readonly TimeSpan LimiteLeituraRecente = TimeSpan.FromHours(48);

    private readonly ITalhaoRepository _talhoes;
    private readonly ILeituraSensorRepository _leituras;
    private readonly IParametrosCulturaService _parametros;
    private readonly IClimaTalhaoService _clima;
    private readonly IUsuarioAtual _usuarioAtual;
    private readonly TimeProvider _relogio;

    public RecomendacaoIrrigacaoService(ITalhaoRepository talhoes, ILeituraSensorRepository leituras,
        IParametrosCulturaService parametros, IClimaTalhaoService clima, IUsuarioAtual usuarioAtual, TimeProvider relogio)
    {
        _talhoes = talhoes;
        _leituras = leituras;
        _parametros = parametros;
        _clima = clima;
        _usuarioAtual = usuarioAtual;
        _relogio = relogio;
    }

    public async Task<RecomendacaoIrrigacaoResponse> RecomendarAsync(int talhaoId, CancellationToken ct = default)
    {
        var talhao = await _talhoes.ObterAcessivelAsync(talhaoId, _usuarioAtual, ct);

        var ultima = (await _leituras.ObterUltimasAsync(talhao.Id, 1, ct)).FirstOrDefault()
                     ?? throw new RegraNegocioException("O talhão ainda não possui leituras de sensor; registre uma leitura para obter a recomendação.");

        var (parametros, generico) = await _parametros.ObterAsync(talhao.Cultura, ct);
        var clima = await _clima.ObterAsync(talhao, dias: 2, ct);

        var chuva48h = clima.Dias.Take(2).Sum(d => d.PrecipitacaoMm);
        var et0Hoje = clima.Dias.FirstOrDefault()?.EvapotranspiracaoMm
                      ?? Evapotranspiracao.EstimarEt0Hargreaves(ultima.TemperaturaAr);

        var resultado = MotorIrrigacao.Calcular(new EntradaIrrigacao(
            parametros, ultima.UmidadeSolo, talhao.AreaHectares, chuva48h, et0Hoje));

        var agora = _relogio.GetUtcNow().UtcDateTime;
        var desatualizada = agora - ultima.DataHora > LimiteLeituraRecente;

        var justificativas = resultado.Justificativas.ToList();
        if (desatualizada)
            justificativas.Add($"Atenção: a última leitura é de {ultima.DataHora:dd/MM/yyyy HH:mm} UTC; confirme a umidade atual do solo antes de irrigar.");
        if (generico)
            justificativas.Add($"A cultura '{talhao.Cultura}' não tem parâmetros cadastrados; foram usados valores genéricos.");

        return new RecomendacaoIrrigacaoResponse
        {
            TalhaoId = talhao.Id,
            NomeTalhao = talhao.Nome,
            Cultura = talhao.Cultura,
            ParametrosGenericos = generico,
            Decisao = resultado.Decisao,
            Prioridade = resultado.Prioridade,
            LaminaRecomendadaMm = resultado.LaminaMm,
            VolumeRecomendadoLitros = resultado.VolumeLitros,
            UmidadeMinima = parametros.UmidadeMinima,
            UmidadeIdeal = parametros.UmidadeIdeal,
            UmidadeMaxima = parametros.UmidadeMaxima,
            DeficitSoloMm = resultado.DeficitSoloMm,
            EvapotranspiracaoCulturaMm = resultado.EvapotranspiracaoCulturaMm,
            ChuvaPrevista48hMm = Math.Round(chuva48h, 1),
            ChuvaEfetivaMm = resultado.ChuvaEfetivaMm,
            Economia = new EconomiaAguaResponse
            {
                VolumeConvencionalLitros = resultado.VolumeConvencionalLitros,
                EconomiaLitros = resultado.EconomiaLitros,
                EconomiaPercentual = resultado.EconomiaPercentual
            },
            Justificativas = justificativas,
            LeituraBase = new LeituraBaseResponse
            {
                Id = ultima.Id,
                DataHora = ultima.DataHora,
                UmidadeSolo = ultima.UmidadeSolo,
                TemperaturaAr = ultima.TemperaturaAr,
                Desatualizada = desatualizada
            },
            FonteClima = clima.Fonte,
            FaseLunar = FaseLunarResponse.De(CalendarioLunar.Calcular(agora)),
            GeradoEm = agora
        };
    }
}
