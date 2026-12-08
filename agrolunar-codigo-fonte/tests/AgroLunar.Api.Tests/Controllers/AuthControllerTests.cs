using System.Net;
using System.Net.Http.Json;
using AgroLunar.Api.Domain.Enums;
using AgroLunar.Api.Tests.Infraestrutura;
using AgroLunar.Api.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AgroLunar.Api.Tests.Controllers;

public class AuthControllerTests : IClassFixture<AgroLunarApiFactory>
{
    private readonly AgroLunarApiFactory _factory;
    private readonly HttpClient _client;

    public AuthControllerTests(AgroLunarApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Login_ReturnsHttpStatusCode200()
    {
        // Arrange
        var request = "/api/auth/login";
        var corpo = new { email = UsuariosSeed.AdminEmail, senha = UsuariosSeed.AdminSenha };

        // Act
        var response = await _client.PostAsJsonAsync(request, corpo);

        // Assert
        response.EnsureSuccessStatusCode(); // Esta linha verifica se o status code é 200
        var token = await response.Content.ReadFromJsonAsync<TokenResponse>(AgroLunarApiFactory.Json);
        Assert.False(string.IsNullOrWhiteSpace(token!.AccessToken));
        Assert.Equal(PapelUsuario.Admin, token.Usuario.Papel);
    }

    [Fact]
    public async Task Me_ComToken_ReturnsHttpStatusCode200()
    {
        var client = await _factory.CriarClienteProdutorAsync();

        var response = await client.GetAsync("/api/auth/me");

        response.EnsureSuccessStatusCode();
        var usuario = await response.Content.ReadFromJsonAsync<UsuarioResponse>(AgroLunarApiFactory.Json);
        Assert.Equal(UsuariosSeed.ProdutorEmail, usuario!.Email);
    }

    [Fact]
    public async Task Login_ComSenhaErrada_Retorna401ComProblemDetails()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login",
            new { email = UsuariosSeed.AdminEmail, senha = "senha-errada" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var problema = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(401, problema!.Status);
    }

    [Fact]
    public async Task Me_SemToken_Retorna401()
    {
        var response = await _client.GetAsync("/api/auth/me");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Registrar_ComSenhaFraca_Retorna400ComErrosDeValidacao()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/registrar", new
        {
            nome = "Teste",
            email = "teste@agrolunar.com",
            senha = "123",
            confirmacaoSenha = "123"
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problema = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("Senha", problema!.Errors.Keys);
    }

    [Fact]
    public async Task Registrar_ComDadosValidos_Retorna201ComPapelProdutor()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/registrar", new
        {
            nome = "Maria Produtora",
            email = $"maria-{Guid.NewGuid():N}@agrolunar.com",
            senha = "Senha@Forte1",
            confirmacaoSenha = "Senha@Forte1"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var token = await response.Content.ReadFromJsonAsync<TokenResponse>(AgroLunarApiFactory.Json);
        Assert.Equal(PapelUsuario.Produtor, token!.Usuario.Papel);
    }

    [Fact]
    public async Task Registrar_ComEmailExistente_Retorna409()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/registrar", new
        {
            nome = "Duplicado",
            email = UsuariosSeed.AdminEmail.ToUpperInvariant(), // e-mail é normalizado
            senha = "Senha@Forte1",
            confirmacaoSenha = "Senha@Forte1"
        });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}
