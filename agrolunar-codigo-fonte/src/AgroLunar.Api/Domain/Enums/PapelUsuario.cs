namespace AgroLunar.Api.Domain.Enums;

/// <summary>Papel (role) do usuário, usado nas regras de autorização.</summary>
public enum PapelUsuario
{
    /// <summary>Acesso total, inclusive exclusão de dados.</summary>
    Admin = 1,

    /// <summary>Consultor técnico: visualiza e gerencia todos os talhões.</summary>
    Agronomo = 2,

    /// <summary>Produtor rural: gerencia apenas os próprios talhões.</summary>
    Produtor = 3
}
