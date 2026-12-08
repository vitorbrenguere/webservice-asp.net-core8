using System.Net;
using System.Net.Http.Json;
using AgroLunar.Api.Domain.Agronomia;
using AgroLunar.Api.Tests.Infraestrutura;
using AgroLunar.Api.ViewModels;

namespace AgroLunar.Api.Tests.Controllers;

public class RecomendacoesControllerTests : IClassFixture<AgroLunarApiFactory>
{
    private readonly AgroLunarApiFactory _factory;

    public RecomendacoesControllerTests(AgroLunarApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Get_ReturnsHttpStatusCode200()
    {
        // Arrange
        var client = await _factory.CriarClienteProdutorAsync();
        var request = $"/api/talhoes/{UsuariosSeed.TalhaoDoProdutor}/recomendacao-irrigacao";

        // Act
        var response = await client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
        var r = await response.Content.ReadFromJsonAsync<RecomendacaoIrrigacaoResponse>(AgroLunarApiFactory.Json);
        Assert.Equal("Soja", r!.Cultura);
        Assert.True(r.LeituraBase.Desatualizada); // leituras do seed são de novembro/2026
        Assert.NotEmpty(r.Justificativas);
        Assert.False(string.IsNullOrWhiteSpace(r.FaseLunar.ManejoTradicional));
    }

    [Fact]
    public async Task Get_SoloComDeficitSemChuva_RecomendaIrrigarHoje()
    {
        var client = await _factory.CriarClienteProdutorAsync();
        var talhaoId = await CriarTalhaoComLeituraAsync(client, umidade: 33, latitude: -15.11);

        var r = await client.GetFromJsonAsync<RecomendacaoIrrigacaoResponse>(
            $"/api/talhoes/{talhaoId}/recomendacao-irrigacao", AgroLunarApiFactory.Json);

        Assert.Equal(DecisaoIrrigacao.IrrigarHoje, r!.Decisao);
        Assert.True(r.VolumeRecomendadoLitros > 0);
        Assert.False(r.LeituraBase.Desatualizada);
    }

    [Fact]
    public async Task Get_ChuvaPrevistaCobreODeficit_RecomendaAdiar()
    {
        _factory.OpenMeteo.ChuvaMmPorDia = 15; // 30 mm em 48h
        try
        {
            var client = await _factory.CriarClienteProdutorAsync();
            var talhaoId = await CriarTalhaoComLeituraAsync(client, umidade: 33, latitude: -15.22);

            var r = await client.GetFromJsonAsync<RecomendacaoIrrigacaoResponse>(
                $"/api/talhoes/{talhaoId}/recomendacao-irrigacao", AgroLunarApiFactory.Json);

            Assert.Equal(DecisaoIrrigacao.AdiarIrrigacao, r!.Decisao);
            Assert.Equal(30, r.ChuvaPrevista48hMm);
            Assert.Equal(100, r.Economia.EconomiaPercentual);
        }
        finally
        {
            _factory.OpenMeteo.ChuvaMmPorDia = 0;
        }
    }

    [Fact]
    public async Task Get_CulturaSemParametros_UsaGenericosEAvisa()
    {
        var client = await _factory.CriarClienteProdutorAsync();
        var talhaoId = await CriarTalhaoComLeituraAsync(client, umidade: 40, latitude: -15.33, cultura: "Trigo");

        var r = await client.GetFromJsonAsync<RecomendacaoIrrigacaoResponse>(
            $"/api/talhoes/{talhaoId}/recomendacao-irrigacao", AgroLunarApiFactory.Json);

        Assert.True(r!.ParametrosGenericos);
        Assert.Contains(r.Justificativas, j => j.Contains("genéricos"));
    }

    [Fact]
    public async Task Get_TalhaoSemLeituras_Retorna422()
    {
        var client = await _factory.CriarClienteProdutorAsync();
        var criado = await client.PostAsJsonAsync("/api/talhoes",
            new { nome = $"Sem leitura {Guid.NewGuid():N}"[..25], cultura = "Milho", areaHectares = 3, latitude = -15.44, longitude = -47 });
        var talhao = await criado.Content.ReadFromJsonAsync<TalhaoResponse>(AgroLunarApiFactory.Json);

        var response = await client.GetAsync($"/api/talhoes/{talhao!.Id}/recomendacao-irrigacao");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Get_TalhaoDeOutroUsuario_Retorna404()
    {
        var client = await _factory.CriarClienteProdutorAsync();

        var response = await client.GetAsync($"/api/talhoes/{UsuariosSeed.TalhaoDoAdmin}/recomendacao-irrigacao");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    /// <summary>Coordenadas distintas por teste evitam reaproveitar o cache de previsão de outro cenário.</summary>
    private static async Task<int> CriarTalhaoComLeituraAsync(HttpClient client, double umidade, double latitude, string cultura = "Soja")
    {
        var criado = await client.PostAsJsonAsync("/api/talhoes", new
        {
            nome = $"Rec {Guid.NewGuid():N}"[..20],
            cultura,
            areaHectares = 2,
            latitude,
            longitude = -47.5
        });
        criado.EnsureSuccessStatusCode();
        var talhao = await criado.Content.ReadFromJsonAsync<TalhaoResponse>(AgroLunarApiFactory.Json);

        var leitura = await client.PostAsJsonAsync($"/api/talhoes/{talhao!.Id}/leituras",
            new { umidadeSolo = umidade, temperaturaAr = 27, precipitacaoMm = 0, consumoAguaLitros = 0 });
        leitura.EnsureSuccessStatusCode();
        return talhao.Id;
    }
}
