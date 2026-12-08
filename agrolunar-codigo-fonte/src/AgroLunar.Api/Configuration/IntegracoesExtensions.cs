using AgroLunar.Api.Integrations.Clima;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;

namespace AgroLunar.Api.Configuration;

public static class IntegracoesExtensions
{
    /// <summary>Clientes HTTP de serviços externos, com resiliência padronizada.</summary>
    public static IServiceCollection AddIntegracoes(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMemoryCache();

        services.AddOptions<OpenMeteoOptions>()
            .Bind(configuration.GetSection(OpenMeteoOptions.Secao))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpClient<IClimaProvider, OpenMeteoClimaProvider>((sp, http) =>
            {
                var options = sp.GetRequiredService<IOptions<OpenMeteoOptions>>().Value;
                http.BaseAddress = new Uri(options.BaseUrl);
                http.DefaultRequestHeaders.UserAgent.ParseAdd("AgroLunar-Api/1.0");
            })
            // Pipeline Polly padrão da Microsoft: rate limiter → timeout total → retry → circuit breaker → timeout por tentativa.
            .AddStandardResilienceHandler()
            .Configure((HttpStandardResilienceOptions resiliencia, IServiceProvider sp) =>
            {
                var options = sp.GetRequiredService<IOptions<OpenMeteoOptions>>().Value;
                var porTentativa = TimeSpan.FromSeconds(options.TimeoutSegundos);

                resiliencia.AttemptTimeout.Timeout = porTentativa;
                resiliencia.Retry.MaxRetryAttempts = options.Tentativas;
                resiliencia.Retry.Delay = TimeSpan.FromMilliseconds(options.AtrasoRetentativaMs);
                resiliencia.TotalRequestTimeout.Timeout = porTentativa * (options.Tentativas + 1) + TimeSpan.FromSeconds(2);

                // Regra do Polly: a janela de amostragem precisa ser >= 2x o timeout da tentativa.
                resiliencia.CircuitBreaker.SamplingDuration = TimeSpan.FromSeconds(Math.Max(30, options.TimeoutSegundos * 2));
            });

        return services;
    }
}
