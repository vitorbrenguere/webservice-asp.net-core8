using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AgroLunar.Api.Middleware;

/// <summary>
/// Garante o Content-Type <c>application/problem+json</c> (RFC 7807) em toda resposta de erro
/// gerada pelo MVC, inclusive os 400 automáticos de validação do [ApiController].
/// O [Produces("application/json")] dos controllers documenta as respostas de sucesso no Swagger,
/// mas também sobrescreveria o tipo dos erros; este filtro roda depois dele e corrige só os ProblemDetails.
/// </summary>
public sealed class ProblemDetailsContentTypeFilter : IAlwaysRunResultFilter, IOrderedFilter
{
    public const string ProblemJson = "application/problem+json";

    // Ordem máxima: executa por último no OnResultExecuting, depois do ProducesAttribute.
    public int Order => int.MaxValue;

    public void OnResultExecuting(ResultExecutingContext context)
    {
        if (context.Result is ObjectResult { Value: ProblemDetails } resultado)
        {
            resultado.ContentTypes.Clear();
            resultado.ContentTypes.Add(ProblemJson);
        }
    }

    public void OnResultExecuted(ResultExecutedContext context) { }
}
