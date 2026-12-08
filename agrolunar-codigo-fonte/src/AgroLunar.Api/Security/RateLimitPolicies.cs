namespace AgroLunar.Api.Security;

public static class RateLimitPolicies
{
    /// <summary>Limita tentativas de login/registro por IP (mitiga força bruta).</summary>
    public const string Auth = "auth";
}
