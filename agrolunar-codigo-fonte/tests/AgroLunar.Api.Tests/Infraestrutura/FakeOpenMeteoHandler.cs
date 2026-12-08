using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;

namespace AgroLunar.Api.Tests.Infraestrutura;

/// <summary>
/// Simula a API da Open-Meteo dentro do processo: os testes não dependem de internet,
/// mas exercitam o cliente HTTP real (URL, desserialização, retry e cache).
/// </summary>
public sealed class FakeOpenMeteoHandler : HttpMessageHandler
{
    private int _chamadas;

    /// <summary>Quando false, responde 503 (serviço fora do ar), o que dispara o fallback.</summary>
    public bool Disponivel { get; set; } = true;

    /// <summary>Chuva prevista para cada dia (mm).</summary>
    public double ChuvaMmPorDia { get; set; }

    public int Chamadas => _chamadas;
    public Uri? UltimaUrl { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref _chamadas);
        UltimaUrl = request.RequestUri;

        if (!Disponivel)
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));

        var query = System.Web.HttpUtility.ParseQueryString(request.RequestUri!.Query);
        var dias = int.Parse(query["forecast_days"] ?? "7", CultureInfo.InvariantCulture);
        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);

        var corpo = new
        {
            latitude = double.Parse(query["latitude"]!, CultureInfo.InvariantCulture),
            longitude = double.Parse(query["longitude"]!, CultureInfo.InvariantCulture),
            daily = new Dictionary<string, object>
            {
                ["time"] = Enumerable.Range(0, dias).Select(i => hoje.AddDays(i).ToString("yyyy-MM-dd")).ToArray(),
                ["temperature_2m_max"] = Enumerable.Repeat(31.0, dias).ToArray(),
                ["temperature_2m_min"] = Enumerable.Repeat(19.0, dias).ToArray(),
                ["precipitation_sum"] = Enumerable.Repeat(ChuvaMmPorDia, dias).ToArray(),
                ["precipitation_probability_max"] = Enumerable.Repeat(ChuvaMmPorDia > 0 ? 80.0 : 10.0, dias).ToArray(),
                // ET0 ausente no último dia: obriga a API a completar via Hargreaves.
                ["et0_fao_evapotranspiration"] = Enumerable.Range(0, dias).Select(i => i == dias - 1 ? (double?)null : 4.5).ToArray()
            }
        };

        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(JsonSerializer.Serialize(corpo), Encoding.UTF8, "application/json")
        });
    }
}
