using AgroLunar.Api.Domain.Enums;

namespace AgroLunar.Api.Security;

/// <summary>Dados do usuário autenticado na requisição corrente, lidos das claims do JWT.</summary>
public interface IUsuarioAtual
{
    int Id { get; }
    PapelUsuario Papel { get; }

    /// <summary>Admin e Agrônomo enxergam todos os talhões; Produtor apenas os seus.</summary>
    bool PodeVerTodosOsTalhoes { get; }
}
