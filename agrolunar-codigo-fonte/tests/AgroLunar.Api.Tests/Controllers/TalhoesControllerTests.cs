using System.Net;
using System.Net.Http.Json;
using AgroLunar.Api.Tests.Infraestrutura;
using AgroLunar.Api.ViewModels;

namespace AgroLunar.Api.Tests.Controllers;

public class TalhoesControllerTests : IClassFixture<AgroLunarApiFactory>
{
    private readonly AgroLunarApiFactory _factory;

    public TalhoesControllerTests(AgroLunarApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Get_ReturnsHttpStatusCode200()
    {
        // Arrange
        var client = await _factory.CriarClienteAdminAsync();
        var request = "/api/talhoes?pagina=1&tamanhoPagina=10";

        // Act
        var response = await client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
        var pagina = await response.Content.ReadFromJsonAsync<PagedResponse<TalhaoResponse>>(AgroLunarApiFactory.Json);
        Assert.True(pagina!.TotalItens >= 3);
    }

    [Fact]
    public async Task GetPorId_ReturnsHttpStatusCode200()
    {
        var client = await _factory.CriarClienteProdutorAsync();

        var response = await client.GetAsync($"/api/talhoes/{UsuariosSeed.TalhaoDoProdutor}");

        response.EnsureSuccessStatusCode();
    }

    [Fact]
    public async Task Get_SemToken_Retorna401()
    {
        var response = await _factory.CreateClient().GetAsync("/api/talhoes");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Get_ComoProdutor_RetornaSomenteTalhoesProprios()
    {
        var client = await _factory.CriarClienteProdutorAsync();

        var pagina = await client.GetFromJsonAsync<PagedResponse<TalhaoResponse>>("/api/talhoes", AgroLunarApiFactory.Json);

        Assert.NotEmpty(pagina!.Itens);
        Assert.DoesNotContain(pagina.Itens, t => t.Id == UsuariosSeed.TalhaoDoAdmin);
    }

    [Fact]
    public async Task GetPorId_TalhaoDeOutroUsuario_Retorna404()
    {
        var client = await _factory.CriarClienteProdutorAsync();

        var response = await client.GetAsync($"/api/talhoes/{UsuariosSeed.TalhaoDoAdmin}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("tamanhoPagina=0")]
    [InlineData("tamanhoPagina=101")]
    [InlineData("pagina=0")]
    public async Task Get_PaginacaoInvalida_Retorna400(string query)
    {
        var client = await _factory.CriarClienteAdminAsync();

        var response = await client.GetAsync($"/api/talhoes?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_Paginacao_RespeitaTamanhoDaPagina()
    {
        var client = await _factory.CriarClienteAdminAsync();

        var pagina = await client.GetFromJsonAsync<PagedResponse<TalhaoResponse>>("/api/talhoes?pagina=1&tamanhoPagina=2", AgroLunarApiFactory.Json);

        Assert.Equal(2, pagina!.Itens.Count);
        Assert.True(pagina.TemProximaPagina);
    }

    [Fact]
    public async Task Post_ComoProdutor_Retorna201EDonoEhOProprioUsuario()
    {
        var client = await _factory.CriarClienteProdutorAsync();
        var novo = new TalhaoRequest
        {
            Nome = $"Talhão Teste {Guid.NewGuid():N}"[..30],
            Cultura = "Feijão",
            AreaHectares = 12.5,
            Latitude = -22.7,
            Longitude = -47.6
        };

        var response = await client.PostAsJsonAsync("/api/talhoes", novo);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        var criado = await response.Content.ReadFromJsonAsync<TalhaoResponse>(AgroLunarApiFactory.Json);
        Assert.Equal(3, criado!.ProprietarioId);
    }

    [Fact]
    public async Task Post_ComLatitudeInvalida_Retorna400()
    {
        var client = await _factory.CriarClienteProdutorAsync();

        var response = await client.PostAsJsonAsync("/api/talhoes", new { nome = "X Inválido", cultura = "Soja", areaHectares = 10, latitude = -200, longitude = 0 });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        // Validação automática do [ApiController] também sai no padrão RFC 7807.
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var corpo = await response.Content.ReadAsStringAsync();
        Assert.Contains("\"errors\"", corpo);
        Assert.Contains("\"traceId\"", corpo);
    }

    [Fact]
    public async Task Post_NomeDuplicadoParaOMesmoDono_Retorna409()
    {
        var client = await _factory.CriarClienteProdutorAsync();

        var response = await client.PostAsJsonAsync("/api/talhoes", new { nome = "Talhão Norte", cultura = "Soja", areaHectares = 10, latitude = -22, longitude = -47 });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ComoProdutor_Retorna403()
    {
        var client = await _factory.CriarClienteProdutorAsync();

        var response = await client.DeleteAsync($"/api/talhoes/{UsuariosSeed.TalhaoDoProdutor}");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
