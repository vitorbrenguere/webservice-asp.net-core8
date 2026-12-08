using System.Net;
using System.Net.Http.Json;
using AgroLunar.Api.Tests.Infraestrutura;
using AgroLunar.Api.ViewModels;

namespace AgroLunar.Api.Tests.Controllers;

public class LeiturasControllerTests : IClassFixture<AgroLunarApiFactory>
{
    private readonly AgroLunarApiFactory _factory;

    public LeiturasControllerTests(AgroLunarApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Get_ReturnsHttpStatusCode200()
    {
        // Arrange
        var client = await _factory.CriarClienteProdutorAsync();
        var request = $"/api/talhoes/{UsuariosSeed.TalhaoDoProdutor}/leituras";

        // Act
        var response = await client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
    }

    [Fact]
    public async Task Get_Paginacao_RetornaMetadadosEOrdemDecrescente()
    {
        var client = await _factory.CriarClienteAdminAsync();

        // O talhão 2 tem 30 leituras no seed e nenhum teste grava nele.
        var pagina = await client.GetFromJsonAsync<PagedResponse<LeituraResponse>>(
            "/api/talhoes/2/leituras?pagina=2&tamanhoPagina=10", AgroLunarApiFactory.Json);

        Assert.Equal(30, pagina!.TotalItens);
        Assert.Equal(3, pagina.TotalPaginas);
        Assert.Equal(10, pagina.Itens.Count);
        Assert.True(pagina.TemPaginaAnterior);
        Assert.True(pagina.TemProximaPagina);
        Assert.True(pagina.Itens.Zip(pagina.Itens.Skip(1)).All(par => par.First.DataHora >= par.Second.DataHora));
    }

    [Fact]
    public async Task Get_FiltroPorPeriodo_RetornaSomenteLeiturasDoIntervalo()
    {
        var client = await _factory.CriarClienteAdminAsync();

        var pagina = await client.GetFromJsonAsync<PagedResponse<LeituraResponse>>(
            "/api/talhoes/2/leituras?de=2026-11-01&ate=2026-11-07T23:59:59", AgroLunarApiFactory.Json);

        Assert.Equal(7, pagina!.TotalItens);
    }

    [Fact]
    public async Task Get_PeriodoInvertido_Retorna400()
    {
        var client = await _factory.CriarClienteAdminAsync();

        var response = await client.GetAsync("/api/talhoes/2/leituras?de=2026-11-10&ate=2026-11-01");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_TalhaoDeOutroUsuario_Retorna404()
    {
        var client = await _factory.CriarClienteProdutorAsync();

        var response = await client.GetAsync($"/api/talhoes/{UsuariosSeed.TalhaoDoAdmin}/leituras");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Post_LeituraValida_Retorna201()
    {
        var client = await _factory.CriarClienteProdutorAsync();

        var response = await client.PostAsJsonAsync($"/api/talhoes/{UsuariosSeed.TalhaoDoProdutor}/leituras",
            new RegistrarLeituraRequest { UmidadeSolo = 27.5, TemperaturaAr = 29.1, PrecipitacaoMm = 0, ConsumoAguaLitros = 4200 });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Post_LeituraNoFuturo_Retorna400()
    {
        var client = await _factory.CriarClienteProdutorAsync();

        var response = await client.PostAsJsonAsync($"/api/talhoes/{UsuariosSeed.TalhaoDoProdutor}/leituras",
            new RegistrarLeituraRequest { DataHora = DateTime.UtcNow.AddDays(2), UmidadeSolo = 30, TemperaturaAr = 25 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_UmidadeForaDaFaixa_Retorna400()
    {
        var client = await _factory.CriarClienteProdutorAsync();

        var response = await client.PostAsJsonAsync($"/api/talhoes/{UsuariosSeed.TalhaoDoProdutor}/leituras",
            new { umidadeSolo = 150, temperaturaAr = 25 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
