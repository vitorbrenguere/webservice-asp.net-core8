using AgroLunar.Api.Domain.Entities;

namespace AgroLunar.Api.Security;

public static class UsuarioAtualExtensions
{
    /// <summary>Filtro de proprietário para consultas: <c>null</c> = todos (Admin/Agrônomo); id = só os do Produtor.</summary>
    public static int? FiltroProprietario(this IUsuarioAtual usuario) =>
        usuario.PodeVerTodosOsTalhoes ? null : usuario.Id;

    public static bool PodeAcessar(this IUsuarioAtual usuario, Talhao talhao) =>
        usuario.PodeVerTodosOsTalhoes || talhao.ProprietarioId == usuario.Id;
}
