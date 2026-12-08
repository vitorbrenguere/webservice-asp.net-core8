using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using AgroLunar.Api.Data;
using AgroLunar.Api.Integrations.Clima;
using AgroLunar.Api.ViewModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace AgroLunar.Api.Tests.Infraestrutura;

/// <summary>
/// Sobe a API real em memória (TestServer) com um banco SQLite temporário e exclusivo.
/// Em produção a API usa SQL Server; nos testes o provider é trocado por SQLite para a
/// suíte rodar em qualquer máquina/CI sem servidor de banco. O schema e o seed vêm do
/// mesmo modelo EF (EnsureCreated), então regras, relacionamentos e dados são idênticos.
/// A Open-Meteo é substituída por <see cref="FakeOpenMeteoHandler"/> (sem internet).
/// </summary>
public class AgroLunarApiFactory : WebApplicationFactory<Program>
{
    public static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _caminhoBanco = Path.Combine(Path.GetTempPath(), $"agrolunar-tests-{Guid.NewGuid():N}.db");

    public FakeOpenMeteoHandler OpenMeteo { get; } = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                // As migrations são específicas do SQL Server; o schema de teste vem do EnsureCreated.
                ["Database:AplicarMigrationsNaInicializacao"] = "false",
                ["RateLimiting:Auth:PermitLimit"] = "1000",
                ["Jwt:Key"] = "chave-exclusiva-dos-testes-com-mais-de-32-caracteres!",
                // Retentativa rápida para os cenários de falha não deixarem a suíte lenta.
                ["OpenMeteo:Tentativas"] = "1",
                ["OpenMeteo:AtrasoRetentativaMs"] = "10",
                ["OpenMeteo:TimeoutSegundos"] = "2"
            });
        });

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<AgroLunarDbContext>>();
            services.RemoveAll<DbContextOptions>();
            services.AddDbContext<AgroLunarDbContext>(o => o.UseSqlite($"Data Source={_caminhoBanco}"));

            // Mantém o cliente tipado e o pipeline de resiliência; troca só o "fio" HTTP.
            services.AddHttpClient<IClimaProvider, OpenMeteoClimaProvider>()
                .ConfigurePrimaryHttpMessageHandler(() => OpenMeteo);
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);
        using var scope = host.Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<AgroLunarDbContext>().Database.EnsureCreated();
        return host;
    }

    /// <summary>Cria um HttpClient já autenticado (Bearer) com um dos usuários do seed.</summary>
    public async Task<HttpClient> CriarClienteAutenticadoAsync(string email, string senha)
    {
        var client = CreateClient();
        var resposta = await client.PostAsJsonAsync("/api/auth/login", new { email, senha });
        resposta.EnsureSuccessStatusCode();

        var token = await resposta.Content.ReadFromJsonAsync<TokenResponse>(Json);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.AccessToken);
        return client;
    }

    public Task<HttpClient> CriarClienteAdminAsync() => CriarClienteAutenticadoAsync(UsuariosSeed.AdminEmail, UsuariosSeed.AdminSenha);
    public Task<HttpClient> CriarClienteAgronomoAsync() => CriarClienteAutenticadoAsync(UsuariosSeed.AgronomoEmail, UsuariosSeed.AgronomoSenha);
    public Task<HttpClient> CriarClienteProdutorAsync() => CriarClienteAutenticadoAsync(UsuariosSeed.ProdutorEmail, UsuariosSeed.ProdutorSenha);

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools(); // libera o arquivo para poder apagá-lo
        if (File.Exists(_caminhoBanco))
            File.Delete(_caminhoBanco);
    }
}

/// <summary>Mesma API, mas com a Open-Meteo "fora do ar" (sempre 503).</summary>
public sealed class AgroLunarApiFactoryClimaOffline : AgroLunarApiFactory
{
    public AgroLunarApiFactoryClimaOffline() => OpenMeteo.Disponivel = false;
}

public static class UsuariosSeed
{
    public const string AdminEmail = "admin@agrolunar.com";
    public const string AdminSenha = "Admin@123";
    public const string AgronomoEmail = "agronomo@agrolunar.com";
    public const string AgronomoSenha = "Agro@123";
    public const string ProdutorEmail = "produtor@agrolunar.com";
    public const string ProdutorSenha = "Produtor@123";

    /// <summary>Talhão do seed pertencente ao Admin (invisível para o Produtor).</summary>
    public const int TalhaoDoAdmin = 3;

    /// <summary>Talhão do seed pertencente ao Produtor.</summary>
    public const int TalhaoDoProdutor = 1;
}
