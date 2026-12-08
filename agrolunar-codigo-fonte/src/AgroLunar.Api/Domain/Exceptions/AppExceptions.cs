namespace AgroLunar.Api.Domain.Exceptions;

/// <summary>
/// Exceção base da aplicação. O middleware global converte cada tipo em um
/// ProblemDetails com o status HTTP correspondente.
/// </summary>
public abstract class AppException : Exception
{
    protected AppException(string message) : base(message) { }

    public abstract int StatusCode { get; }
    public abstract string Titulo { get; }
}

/// <summary>Recurso inexistente ou inacessível para o usuário atual (404).</summary>
public sealed class RecursoNaoEncontradoException : AppException
{
    public RecursoNaoEncontradoException(string recurso, object id)
        : base($"{recurso} com id '{id}' não foi encontrado.") { }

    public override int StatusCode => StatusCodes.Status404NotFound;
    public override string Titulo => "Recurso não encontrado";
}

/// <summary>Conflito com o estado atual, ex.: e-mail já cadastrado (409).</summary>
public sealed class ConflitoException : AppException
{
    public ConflitoException(string message) : base(message) { }

    public override int StatusCode => StatusCodes.Status409Conflict;
    public override string Titulo => "Conflito";
}

/// <summary>Violação de regra de negócio com entrada sintaticamente válida (422).</summary>
public sealed class RegraNegocioException : AppException
{
    public RegraNegocioException(string message) : base(message) { }

    public override int StatusCode => StatusCodes.Status422UnprocessableEntity;
    public override string Titulo => "Regra de negócio violada";
}

/// <summary>Credenciais inválidas (401).</summary>
public sealed class CredenciaisInvalidasException : AppException
{
    public CredenciaisInvalidasException() : base("E-mail ou senha inválidos.") { }

    public override int StatusCode => StatusCodes.Status401Unauthorized;
    public override string Titulo => "Não autenticado";
}

/// <summary>Usuário autenticado sem permissão para a operação (403).</summary>
public sealed class AcessoNegadoException : AppException
{
    public AcessoNegadoException(string message) : base(message) { }

    public override int StatusCode => StatusCodes.Status403Forbidden;
    public override string Titulo => "Acesso negado";
}

/// <summary>Dependência indisponível e sem alternativa de fallback (503).</summary>
public sealed class ServicoIndisponivelException : AppException
{
    public ServicoIndisponivelException(string message) : base(message) { }

    public override int StatusCode => StatusCodes.Status503ServiceUnavailable;
    public override string Titulo => "Serviço indisponível";
}
