using AgroLunar.Api.Domain.Enums;

namespace AgroLunar.Api.Security;

/// <summary>Nomes de papéis e policies usados em [Authorize].</summary>
public static class Papeis
{
    public const string Admin = nameof(PapelUsuario.Admin);
    public const string Agronomo = nameof(PapelUsuario.Agronomo);
    public const string Produtor = nameof(PapelUsuario.Produtor);

    /// <summary>Papéis com visão sobre todos os talhões, não só os próprios.</summary>
    public const string AdminOuAgronomo = Admin + "," + Agronomo;
}

public static class Policies
{
    /// <summary>Somente administradores (ex.: exclusões).</summary>
    public const string SomenteAdmin = nameof(SomenteAdmin);

}
