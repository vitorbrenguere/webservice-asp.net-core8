using System.Net;
using System.Net.Http.Json;
using AgroLunar.Api.Domain.Agronomia;
using AgroLunar.Api.Tests.Infraestrutura;
using AgroLunar.Api.ViewModels;

namespace AgroLunar.Api.Tests.Controllers;

public class RelatoriosControllerTests : IClassFixture<AgroLunarApiFactory>
{
    // Período coberto pelas leituras do seed (30 leituras diárias por talhão)
    private const string Novembro = "de=2026-11-01&ate=2026-11-30";

    private readonly AgroLunarApiFactory _factory;

    public RelatoriosControllerTests(AgroLunarApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Get_ReturnsHttpStatusCode200()
    {
        // Arrange
        var client = await _factory.CriarClienteAdminAsync();
        var request = $"/api/relatorios/esg-hidrico?{Novembro}";

        // Act
        var response = await client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
        var relatorio = await response.Content.ReadFromJsonAsync<RelatorioEsgResponse>(AgroLunarApiFactory.Json);
        Assert.Equal(3, relatorio!.TalhoesComDados);
        Assert.True(relatorio.Totais.EconomiaLitros > 0);
        Assert.NotEqual(ClassificacaoEsg.SemDados, relatorio.Totais.Classificacao);
    }

    [Fact]
    public async Task Get_TotaisBatemComASomaDosTalhoes()
    {
        var client = await _factory.CriarClienteAdminAsync();

        var r = await client.GetFromJsonAsync<RelatorioEsgResponse>($"/api/relatorios/esg-hidrico?{Novembro}&tamanhoPagina=100", AgroLunarApiFactory.Json);

        Assert.Equal(r!.Totais.ConsumoRealLitros, r.Talhoes.Itens.Sum(t => t.Indicadores.ConsumoRealLitros), precision: 0);
        Assert.Equal(r.Totais.ConsumoConvencionalLitros, r.Talhoes.Itens.Sum(t => t.Indicadores.ConsumoConvencionalLitros), precision: 0);
        Assert.All(r.Talhoes.Itens, t =>
        {
            Assert.Equal(30, t.LeiturasNoPeriodo);
            Assert.Equal(30, t.DiasMonitorados); // "ate" sem hora inclui o dia 30 inteiro
        });
    }

    [Fact]
    public async Task Get_Paginacao_DetalhePaginadoMasTotaisDeTodosOsTalhoes()
    {
        var client = await _factory.CriarClienteAdminAsync();

        var completo = await client.GetFromJsonAsync<RelatorioEsgResponse>($"/api/relatorios/esg-hidrico?{Novembro}", AgroLunarApiFactory.Json);
        var pagina = await client.GetFromJsonAsync<RelatorioEsgResponse>($"/api/relatorios/esg-hidrico?{Novembro}&pagina=2&tamanhoPagina=1", AgroLunarApiFactory.Json);

        Assert.Single(pagina!.Talhoes.Itens);
        Assert.Equal(3, pagina.Talhoes.TotalItens);
        Assert.Equal(3, pagina.Talhoes.TotalPaginas);
        Assert.Equal(completo!.Totais.EconomiaLitros, pagina.Totais.EconomiaLitros);
    }

    [Fact]
    public async Task Get_ComoProdutor_ConsideraSomenteTalhoesProprios()
    {
        var client = await _factory.CriarClienteProdutorAsync();

        var r = await client.GetFromJsonAsync<RelatorioEsgResponse>($"/api/relatorios/esg-hidrico?{Novembro}", AgroLunarApiFactory.Json);

        Assert.Equal(2, r!.TalhoesComDados);
        Assert.DoesNotContain(r.Talhoes.Itens, t => t.TalhaoId == UsuariosSeed.TalhaoDoAdmin);
    }

    [Fact]
    public async Task Get_SemPeriodo_UsaPadraoDe30Dias()
    {
        var client = await _factory.CriarClienteAgronomoAsync();

        var response = await client.GetAsync("/api/relatorios/esg-hidrico");

        response.EnsureSuccessStatusCode();
        var r = await response.Content.ReadFromJsonAsync<RelatorioEsgResponse>(AgroLunarApiFactory.Json);
        Assert.InRange((r!.Ate - r.De).TotalDays, 29, 30);
    }

    [Theory]
    [InlineData("de=2026-11-30&ate=2026-11-01")]   // invertido
    [InlineData("de=2024-01-01&ate=2026-01-01")]   // acima de 366 dias
    [InlineData("tamanhoPagina=500")]
    public async Task Get_ParametrosInvalidos_Retorna400(string query)
    {
        var client = await _factory.CriarClienteAdminAsync();

        var response = await client.GetAsync($"/api/relatorios/esg-hidrico?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Get_TalhaoDeOutroUsuario_Retorna404()
    {
        var client = await _factory.CriarClienteProdutorAsync();

        var response = await client.GetAsync($"/api/relatorios/esg-hidrico?talhaoId={UsuariosSeed.TalhaoDoAdmin}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
