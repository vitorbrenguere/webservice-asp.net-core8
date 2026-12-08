using AgroLunar.Api.Domain.Agronomia;
using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.Domain.Exceptions;
using AgroLunar.Api.DTOs;
using AgroLunar.Api.Integrations.Clima;
using AgroLunar.Api.Repositories;

namespace AgroLunar.Api.Services;

/// <summary>Obtém o clima de um talhão: Open-Meteo primeiro; se falhar, estimativa pelas leituras locais.</summary>
public interface IClimaTalhaoService
{
    Task<ClimaTalhao> ObterAsync(Talhao talhao, int dias, CancellationToken ct = default);
}

public sealed class ClimaTalhaoService : IClimaTalhaoService
{
    /// <summary>Quantas leituras recentes entram na estimativa de fallback.</summary>
    private const int LeiturasParaFallback = 14;

    private readonly IClimaProvider _provider;
    private readonly ILeituraSensorRepository _leituras;
    private readonly TimeProvider _relogio;

    public ClimaTalhaoService(IClimaProvider provider, ILeituraSensorRepository leituras, TimeProvider relogio)
    {
        _provider = provider;
        _leituras = leituras;
        _relogio = relogio;
    }

    public async Task<ClimaTalhao> ObterAsync(Talhao talhao, int dias, CancellationToken ct = default)
    {
        var externo = await _provider.ObterPrevisaoAsync(talhao.Latitude, talhao.Longitude, dias, ct);
        if (externo is not null)
        {
            // Completa a ET0 por Hargreaves quando a fonte não a informar para algum dia.
            var completos = externo.Dias.Select(CompletarEvapotranspiracao).ToList();
            return new ClimaTalhao(completos, externo.DoCache ? FonteClima.OpenMeteoCache : FonteClima.OpenMeteo, null);
        }

        return await EstimarPorLeiturasAsync(talhao, dias, ct);
    }

    /// <summary>
    /// Fallback por persistência: assume que os próximos dias repetem a média recente
    /// medida pelos sensores do próprio talhão (temperatura e chuva diária média).
    /// </summary>
    private async Task<ClimaTalhao> EstimarPorLeiturasAsync(Talhao talhao, int dias, CancellationToken ct)
    {
        var recentes = await _leituras.ObterUltimasAsync(talhao.Id, LeiturasParaFallback, ct);
        if (recentes.Count == 0)
            throw new ServicoIndisponivelException(
                "O serviço de clima externo está indisponível e o talhão ainda não possui leituras para estimativa local.");

        var temperaturaMedia = recentes.Average(l => l.TemperaturaAr);
        var diasCobertos = Math.Max(1, (recentes[0].DataHora.Date - recentes[^1].DataHora.Date).Days + 1);
        var chuvaDiariaMedia = recentes.Sum(l => l.PrecipitacaoMm) / diasCobertos;
        var et0 = Evapotranspiracao.EstimarEt0Hargreaves(temperaturaMedia);

        var hoje = DateOnly.FromDateTime(_relogio.GetUtcNow().UtcDateTime);
        var previsao = Enumerable.Range(0, dias)
            .Select(i => new PrevisaoDiaria(
                hoje.AddDays(i),
                TemperaturaMaxima: null,
                TemperaturaMinima: null,
                TemperaturaMedia: Math.Round(temperaturaMedia, 1),
                PrecipitacaoMm: Math.Round(chuvaDiariaMedia, 1),
                ProbabilidadeChuva: null,
                EvapotranspiracaoMm: et0))
            .ToList();

        return new ClimaTalhao(previsao, FonteClima.LeiturasLocais,
            $"Previsão externa indisponível. Estimativa baseada nas {recentes.Count} leituras mais recentes do talhão.");
    }

    private static PrevisaoDiaria CompletarEvapotranspiracao(PrevisaoDiaria dia)
    {
        if (dia.EvapotranspiracaoMm is not null || dia.TemperaturaMedia is null)
            return dia;

        var amplitude = dia.TemperaturaMaxima is { } max && dia.TemperaturaMinima is { } min ? max - min : 10;
        return dia with { EvapotranspiracaoMm = Evapotranspiracao.EstimarEt0Hargreaves(dia.TemperaturaMedia.Value, amplitude) };
    }
}
