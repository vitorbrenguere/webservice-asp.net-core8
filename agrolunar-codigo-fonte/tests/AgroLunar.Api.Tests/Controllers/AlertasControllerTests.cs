using System.Net;
using System.Net.Http.Json;
using AgroLunar.Api.Domain.Enums;
using AgroLunar.Api.Tests.Infraestrutura;
using AgroLunar.Api.ViewModels;

namespace AgroLunar.Api.Tests.Controllers;

public class AlertasControllerTests : IClassFixture<AgroLunarApiFactory>
{
    private readonly AgroLunarApiFactory _factory;

    public AlertasControllerTests(AgroLunarApiFactory factory) => _factory = factory;

    [Fact]
    public async Task Get_ReturnsHttpStatusCode200()
    {
        // Arrange
        var client = await _factory.CriarClienteAdminAsync();
        var request = "/api/alertas?pagina=1&tamanhoPagina=5";

        // Act
        var response = await client.GetAsync(request);

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
        var pagina = await response.Content.ReadFromJsonAsync<PagedResponse<AlertaResponse>>(AgroLunarApiFactory.Json);
        Assert.True(pagina!.TotalItens >= 10); // alertas do seed
        Assert.True(pagina.Itens.Count <= 5);
    }

    [Fact]
    public async Task GetResumo_ReturnsHttpStatusCode200()
    {
        var client = await _factory.CriarClienteAgronomoAsync();

        var response = await client.GetAsync("/api/alertas/resumo");

        response.EnsureSuccessStatusCode();
        var resumo = await response.Content.ReadFromJsonAsync<ResumoAlertasResponse>(AgroLunarApiFactory.Json);
        Assert.Equal(resumo!.TotalAbertos, resumo.PorSeveridade.Values.Sum());
        Assert.Equal(resumo.TotalAbertos, resumo.PorTipo.Values.Sum());
    }

    [Fact]
    public async Task PostLeituraCritica_GeraAlertaAutomaticoSemDuplicar()
    {
        var client = await _factory.CriarClienteProdutorAsync();
        var talhaoId = await CriarTalhaoAsync(client);

        var primeira = await RegistrarLeituraAsync(client, talhaoId, umidade: 18);
        var segunda = await RegistrarLeituraAsync(client, talhaoId, umidade: 17);

        var alerta = Assert.Single(primeira.AlertasGerados);
        Assert.Equal(TipoAlerta.UmidadeCritica, alerta.Tipo);
        Assert.Equal(NivelPrioridade.Alta, alerta.Severidade);
        Assert.Equal(primeira.Leitura.Id, alerta.LeituraSensorId);
        Assert.False(string.IsNullOrWhiteSpace(alerta.NomeTalhao));
        Assert.Empty(segunda.AlertasGerados); // já existe um alerta aberto do mesmo tipo

        var abertos = await client.GetFromJsonAsync<PagedResponse<AlertaResponse>>(
            $"/api/alertas?talhaoId={talhaoId}&resolvido=false", AgroLunarApiFactory.Json);
        Assert.Equal(1, abertos!.TotalItens);
    }

    [Fact]
    public async Task PostLeituraMaisGrave_EscalonaAlertaAbertoEmVezDeIgnorar()
    {
        var client = await _factory.CriarClienteProdutorAsync();
        var talhaoId = await CriarTalhaoAsync(client);

        var moderada = await RegistrarLeituraAsync(client, talhaoId, umidade: 22); // Média (mínimo 25%)
        var grave = await RegistrarLeituraAsync(client, talhaoId, umidade: 15);    // Alta (mais de 5 pontos abaixo)

        var original = Assert.Single(moderada.AlertasGerados);
        Assert.Equal(NivelPrioridade.Media, original.Severidade);

        Assert.Empty(grave.AlertasGerados);
        var escalonado = Assert.Single(grave.AlertasEscalonados);
        Assert.Equal(original.Id, escalonado.Id); // mesmo alerta, agora mais grave
        Assert.Equal(NivelPrioridade.Alta, escalonado.Severidade);
        Assert.Equal(grave.Leitura.Id, escalonado.LeituraSensorId);
        Assert.Contains("15,0%", escalonado.Mensagem);
    }

    [Fact]
    public async Task PostLeituraComDesperdicio_GeraAlertasEsg()
    {
        var client = await _factory.CriarClienteProdutorAsync();
        var talhaoId = await CriarTalhaoAsync(client); // 2 ha de soja: limite = 6 mm × 10.000 × 2 × 1,2 = 144.000 L

        var registrada = await RegistrarLeituraAsync(client, talhaoId, umidade: 35, chuva: 15, consumo: 200_000);

        var tipos = registrada.AlertasGerados.Select(a => a.Tipo).ToList();
        Assert.Contains(TipoAlerta.ConsumoExcessivo, tipos);
        Assert.Contains(TipoAlerta.IrrigacaoDesnecessaria, tipos);
    }

    [Fact]
    public async Task PatchResolver_Retorna200ESegundaVezRetorna409()
    {
        var client = await _factory.CriarClienteProdutorAsync();
        var talhaoId = await CriarTalhaoAsync(client);
        var alerta = (await RegistrarLeituraAsync(client, talhaoId, umidade: 20)).AlertasGerados.Single();

        var resolver = await client.PatchAsJsonAsync($"/api/alertas/{alerta.Id}/resolver", new { observacao = "Irrigação de 10 mm aplicada" });
        var repetido = await client.PatchAsJsonAsync($"/api/alertas/{alerta.Id}/resolver", new { observacao = "de novo" });

        resolver.EnsureSuccessStatusCode();
        var resolvido = await resolver.Content.ReadFromJsonAsync<AlertaResponse>(AgroLunarApiFactory.Json);
        Assert.True(resolvido!.Resolvido);
        Assert.Equal(3, resolvido.ResolvidoPorId); // produtor do seed
        Assert.Equal("Irrigação de 10 mm aplicada", resolvido.ObservacaoResolucao);
        Assert.Equal(HttpStatusCode.Conflict, repetido.StatusCode);

        // Depois de resolvido, uma nova ocorrência volta a gerar alerta.
        var novaOcorrencia = await RegistrarLeituraAsync(client, talhaoId, umidade: 19);
        Assert.Single(novaOcorrencia.AlertasGerados);
    }

    [Fact]
    public async Task Get_AlertaDeTalhaoDeOutroUsuario_Retorna404()
    {
        var admin = await _factory.CriarClienteAdminAsync();
        var talhaoDoAdmin = await CriarTalhaoAsync(admin);
        var alerta = (await RegistrarLeituraAsync(admin, talhaoDoAdmin, umidade: 15)).AlertasGerados.Single();
        var produtor = await _factory.CriarClienteProdutorAsync();

        var response = await produtor.GetAsync($"/api/alertas/{alerta.Id}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_FiltroComTipoInexistente_Retorna400()
    {
        var client = await _factory.CriarClienteAdminAsync();

        var response = await client.GetAsync("/api/alertas?tipo=Terremoto");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private static async Task<int> CriarTalhaoAsync(HttpClient client)
    {
        var criado = await client.PostAsJsonAsync("/api/talhoes", new
        {
            nome = $"Alerta {Guid.NewGuid():N}"[..20],
            cultura = "Soja",
            areaHectares = 2,
            latitude = -16.5,
            longitude = -48.5
        });
        criado.EnsureSuccessStatusCode();
        return (await criado.Content.ReadFromJsonAsync<TalhaoResponse>(AgroLunarApiFactory.Json))!.Id;
    }

    private static async Task<LeituraRegistradaResponse> RegistrarLeituraAsync(HttpClient client, int talhaoId,
        double umidade, double chuva = 0, double consumo = 0)
    {
        var response = await client.PostAsJsonAsync($"/api/talhoes/{talhaoId}/leituras",
            new { umidadeSolo = umidade, temperaturaAr = 26, precipitacaoMm = chuva, consumoAguaLitros = consumo });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<LeituraRegistradaResponse>(AgroLunarApiFactory.Json))!;
    }
}
