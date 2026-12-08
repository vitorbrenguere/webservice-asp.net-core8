using System.Net;
using System.Net.Http.Json;
using AgroLunar.Api.DTOs;
using AgroLunar.Api.Tests.Infraestrutura;
using AgroLunar.Api.ViewModels;

namespace AgroLunar.Api.Tests.Controllers;

public class PrevisaoControllerTests : IClassFixture<AgroLunarApiFactory>
{
    private readonly AgroLunarApiFactory _factory;

    public PrevisaoControllerTests(AgroLunarApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Get_ReturnsHttpStatusCode200()
    {
        // Arrange
        var client = await _factory.CriarClienteProdutorAsync();
        var request = $"/api/talhoes/{UsuariosSeed.TalhaoDoProdutor}/previsao?dias=7";

        // Act
        var response = await client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
        var previsao = await response.Content.ReadFromJsonAsync<PrevisaoTalhaoResponse>(AgroLunarApiFactory.Json);
        Assert.Equal(7, previsao!.Dias.Count);
        Assert.Contains(previsao.Fonte, new[] { FonteClima.OpenMeteo, FonteClima.OpenMeteoCache });
        Assert.False(string.IsNullOrWhiteSpace(previsao.FaseLunarAtual.Nome));
        Assert.All(previsao.Dias, d => Assert.NotNull(d.EvapotranspiracaoMm)); // ET0 ausente foi completada
    }

    [Fact]
    public async Task Get_EnviaCoordenadasDoTalhaoComPontoDecimal()
    {
        var client = await _factory.CriarClienteAdminAsync();

        await client.GetAsync("/api/talhoes/3/previsao?dias=2");

        // Talhão 3 do seed: -21.2101, -45.0012. Ponto decimal mesmo com cultura pt-BR.
        Assert.Contains("latitude=-21.2101", _factory.OpenMeteo.UltimaUrl!.Query);
        Assert.Contains("longitude=-45.0012", _factory.OpenMeteo.UltimaUrl.Query);
    }

    [Fact]
    public async Task Get_SegundaConsulta_UsaCacheSemChamarApiExterna()
    {
        var client = await _factory.CriarClienteAdminAsync();
        const string url = "/api/talhoes/2/previsao?dias=4";

        var primeira = await client.GetFromJsonAsync<PrevisaoTalhaoResponse>(url, AgroLunarApiFactory.Json);
        var chamadasAntes = _factory.OpenMeteo.Chamadas;
        var segunda = await client.GetFromJsonAsync<PrevisaoTalhaoResponse>(url, AgroLunarApiFactory.Json);

        Assert.Equal(FonteClima.OpenMeteo, primeira!.Fonte);
        Assert.Equal(FonteClima.OpenMeteoCache, segunda!.Fonte);
        Assert.Equal(chamadasAntes, _factory.OpenMeteo.Chamadas);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(17)]
    public async Task Get_HorizonteInvalido_Retorna400(int dias)
    {
        var client = await _factory.CriarClienteAdminAsync();

        var response = await client.GetAsync($"/api/talhoes/1/previsao?dias={dias}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_TalhaoDeOutroUsuario_Retorna404()
    {
        var client = await _factory.CriarClienteProdutorAsync();

        var response = await client.GetAsync($"/api/talhoes/{UsuariosSeed.TalhaoDoAdmin}/previsao");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

/// <summary>Cenário com a Open-Meteo fora do ar: a API deve responder 200 usando as leituras locais.</summary>
public class PrevisaoControllerFallbackTests : IClassFixture<AgroLunarApiFactoryClimaOffline>
{
    private readonly AgroLunarApiFactoryClimaOffline _factory;

    public PrevisaoControllerFallbackTests(AgroLunarApiFactoryClimaOffline factory) => _factory = factory;

    [Fact]
    public async Task Get_ApiExternaIndisponivel_Retorna200ComFallbackDeLeiturasLocais()
    {
        var client = await _factory.CriarClienteAdminAsync();

        var response = await client.GetAsync("/api/talhoes/1/previsao?dias=3");

        response.EnsureSuccessStatusCode();
        var previsao = await response.Content.ReadFromJsonAsync<PrevisaoTalhaoResponse>(AgroLunarApiFactory.Json);
        Assert.Equal(FonteClima.LeiturasLocais, previsao!.Fonte);
        Assert.NotNull(previsao.Observacao);
        Assert.Equal(3, previsao.Dias.Count);
        Assert.True(_factory.OpenMeteo.Chamadas >= 2, "deveria ter tentado de novo antes do fallback");
    }

    [Fact]
    public async Task Get_ApiIndisponivelETalhaoSemLeituras_Retorna503()
    {
        var client = await _factory.CriarClienteAdminAsync();
        var criado = await client.PostAsJsonAsync("/api/talhoes",
            new { nome = "Talhão Sem Sensores", cultura = "Soja", areaHectares = 5, latitude = -10.5, longitude = -50.5 });
        var talhao = await criado.Content.ReadFromJsonAsync<TalhaoResponse>(AgroLunarApiFactory.Json);

        var response = await client.GetAsync($"/api/talhoes/{talhao!.Id}/previsao");

        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
    }
}
