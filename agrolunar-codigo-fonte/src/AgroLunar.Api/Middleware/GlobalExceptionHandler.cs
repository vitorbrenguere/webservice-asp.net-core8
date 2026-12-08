using AgroLunar.Api.Domain.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace AgroLunar.Api.Middleware;

/// <summary>
/// Tratamento global de exceções, plugado no pipeline pelo middleware
/// <c>app.UseExceptionHandler()</c> (padrão IExceptionHandler do .NET 8).
/// Toda falha não tratada vira uma resposta <see cref="ProblemDetails"/> (RFC 7807)
/// com status HTTP coerente e traceId para correlacionar com os logs.
/// Stack trace e detalhes internos aparecem apenas em Development.
/// </summary>
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails;
    private readonly IHostEnvironment _ambiente;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(IProblemDetailsService problemDetails, IHostEnvironment ambiente,
        ILogger<GlobalExceptionHandler> logger)
    {
        _problemDetails = problemDetails;
        _ambiente = ambiente;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, titulo, detalhe) = Classificar(exception);

        if (status >= StatusCodes.Status500InternalServerError)
            _logger.LogError(exception, "Erro não tratado em {Metodo} {Caminho}", httpContext.Request.Method, httpContext.Request.Path);
        else
            _logger.LogInformation("Requisição recusada com {Status}: {Mensagem}", status, exception.Message);

        var problema = new ProblemDetails
        {
            Status = status,
            Title = titulo,
            Detail = detalhe,
            Instance = httpContext.Request.Path
        };

        if (_ambiente.IsDevelopment() && status >= StatusCodes.Status500InternalServerError)
            problema.Extensions["exception"] = exception.ToString();

        httpContext.Response.StatusCode = status;
        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problema,
            Exception = exception
        });
    }

    private (int Status, string Titulo, string Detalhe) Classificar(Exception exception) => exception switch
    {
        AppException app => (app.StatusCode, app.Titulo, app.Message),

        UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Não autenticado", exception.Message),

        // Violação de UNIQUE/FK que escapou das validações do service (ex.: duas requisições simultâneas).
        // 2601/2627 = chave única duplicada; 547 = violação de chave estrangeira.
        DbUpdateException { InnerException: SqlException { Number: 2601 or 2627 or 547 } } =>
            (StatusCodes.Status409Conflict, "Conflito de dados", "A operação viola uma restrição de integridade do banco."),

        BadHttpRequestException bad => (bad.StatusCode, "Requisição inválida", bad.Message),

        OperationCanceledException => (499, "Requisição cancelada", "O cliente encerrou a requisição."),

        _ => (StatusCodes.Status500InternalServerError, "Erro interno",
              _ambiente.IsDevelopment() ? exception.Message : "Ocorreu um erro inesperado. Informe o traceId ao suporte.")
    };
}
