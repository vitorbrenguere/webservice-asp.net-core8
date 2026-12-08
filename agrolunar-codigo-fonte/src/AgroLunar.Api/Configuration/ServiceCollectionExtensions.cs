using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using AgroLunar.Api.Data;
using AgroLunar.Api.Middleware;
using AgroLunar.Api.Repositories;
using AgroLunar.Api.Security;
using AgroLunar.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace AgroLunar.Api.Configuration;

/// <summary>Registro de dependências agrupado por camada, para o Program.cs ficar enxuto.</summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCamadaDeDados(this IServiceCollection services)
    {
        // Lambda com IServiceProvider: a connection string é lida tarde, o que permite
        // que os testes de integração a substituam.
        services.AddDbContext<AgroLunarDbContext>((sp, options) =>
        {
            var connectionString = sp.GetRequiredService<IConfiguration>().GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection não configurada.");
            options.UseSqlServer(connectionString, sql =>
                sql.EnableRetryOnFailure(maxRetryCount: 6, maxRetryDelay: TimeSpan.FromSeconds(10), errorNumbersToAdd: null));
        });

        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<ITalhaoRepository, TalhaoRepository>();
        services.AddScoped<ILeituraSensorRepository, LeituraSensorRepository>();
        services.AddScoped<ICulturaParametroRepository, CulturaParametroRepository>();
        services.AddScoped<IAlertaRepository, AlertaRepository>();
        services.AddScoped<IRelatorioRepository, RelatorioRepository>();

        services.AddHealthChecks().AddDbContextCheck<AgroLunarDbContext>("banco");
        return services;
    }

    public static IServiceCollection AddCamadaDeNegocio(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddOptions<EsgOptions>()
            .BindConfiguration(EsgOptions.Secao)
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITalhaoService, TalhaoService>();
        services.AddScoped<ILeituraSensorService, LeituraSensorService>();
        services.AddScoped<IClimaTalhaoService, ClimaTalhaoService>();
        services.AddScoped<IPrevisaoService, PrevisaoService>();
        services.AddScoped<IParametrosCulturaService, ParametrosCulturaService>();
        services.AddScoped<IRecomendacaoIrrigacaoService, RecomendacaoIrrigacaoService>();
        services.AddScoped<IAlertaService, AlertaService>();
        services.AddScoped<IRelatorioEsgService, RelatorioEsgService>();
        return services;
    }

    public static IServiceCollection AddSeguranca(this IServiceCollection services, IConfiguration configuration)
    {
        // Falha na inicialização se o JWT estiver mal configurado (ex.: chave curta demais).
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.Secao))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpContextAccessor();
        services.AddScoped<IUsuarioAtual, UsuarioAtual>();
        services.AddSingleton<ISenhaHasher, Pbkdf2SenhaHasher>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        // Parâmetros de validação vêm do IOptions<JwtOptions> (lidos tarde, testáveis).
        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>>((bearer, jwt) =>
            {
                bearer.MapInboundClaims = true;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Value.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwt.Value.Audience,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Value.Key)),
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(Policies.SomenteAdmin, p => p.RequireRole(Papeis.Admin));

        services.AddRateLimiter(options =>
        {
            var secao = configuration.GetSection("RateLimiting:Auth");
            var limite = secao.GetValue("PermitLimit", 10);
            var janela = TimeSpan.FromSeconds(secao.GetValue("JanelaSegundos", 60));

            options.AddPolicy(RateLimitPolicies.Auth, httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    httpContext.Connection.RemoteIpAddress?.ToString() ?? "desconhecido",
                    _ => new FixedWindowRateLimiterOptions { PermitLimit = limite, Window = janela, QueueLimit = 0 }));

            options.OnRejected = async (context, ct) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                var problemDetails = context.HttpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
                await problemDetails.WriteAsync(new ProblemDetailsContext
                {
                    HttpContext = context.HttpContext,
                    ProblemDetails =
                    {
                        Status = StatusCodes.Status429TooManyRequests,
                        Title = "Muitas requisições",
                        Detail = "Limite de tentativas excedido. Aguarde e tente novamente."
                    }
                });
            };
        });

        return services;
    }

    public static IServiceCollection AddApresentacao(this IServiceCollection services)
    {
        services.AddControllers(o => o.Filters.Add(new ProblemDetailsContentTypeFilter()))
            .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        // ProblemDetails padronizado (RFC 7807) para erros, inclusive 401/403/404 sem corpo.
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = ctx =>
            {
                ctx.ProblemDetails.Instance ??= ctx.HttpContext.Request.Path;
                ctx.ProblemDetails.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;
            };
        });
        services.AddExceptionHandler<GlobalExceptionHandler>();

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "AgroLunar API",
                Version = "v1",
                Description = "API ESG/AgTech para monitoramento de talhões, sensores IoT e uso sustentável de água."
            });

            var xml = Path.Combine(AppContext.BaseDirectory, "AgroLunar.Api.xml");
            if (File.Exists(xml))
                options.IncludeXmlComments(xml);

            var esquema = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "Cole apenas o token JWT obtido em /api/auth/login.",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            };
            options.AddSecurityDefinition("Bearer", esquema);
            options.AddSecurityRequirement(new OpenApiSecurityRequirement { [esquema] = Array.Empty<string>() });
        });

        return services;
    }
}
