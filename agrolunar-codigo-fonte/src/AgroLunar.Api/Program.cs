using AgroLunar.Api.Configuration;

var builder = WebApplication.CreateBuilder(args);

// ---- Serviços, registrados por camada ----
builder.Services
    .AddApresentacao()                          // Controllers, ProblemDetails, Swagger
    .AddSeguranca(builder.Configuration)        // JWT, policies, rate limiting
    .AddCamadaDeNegocio()                       // Services
    .AddIntegracoes(builder.Configuration)      // Open-Meteo (HTTP resiliente + cache)
    .AddCamadaDeDados();                        // EF Core + SQL Server, Repositories, health check

var app = builder.Build();

app.AplicarMigrations();

// ---- Pipeline HTTP (a ordem importa) ----
app.UseExceptionHandler();   // middleware global: exceções viram ProblemDetails
app.UseStatusCodePages();    // 401/403/404 sem corpo também viram ProblemDetails

if (app.Configuration.GetValue("Swagger:Habilitado", app.Environment.IsDevelopment()))
{
    app.UseSwagger();
    app.UseSwaggerUI(o => o.DocumentTitle = "AgroLunar API");
}

app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

app.Run();

/// <summary>Exposto para os testes de integração (WebApplicationFactory).</summary>
public partial class Program { }
