namespace AgroLunar.Api.Domain;

public static class DataHoraExtensions
{
    /// <summary>
    /// Normaliza para UTC. Datas sem fuso (ex.: "2026-11-01" na query string) são
    /// interpretadas como UTC, e não como horário local do servidor, que muda entre máquina e container.
    /// </summary>
    public static DateTime ComoUtc(this DateTime valor) => valor.Kind switch
    {
        DateTimeKind.Utc => valor,
        DateTimeKind.Local => valor.ToUniversalTime(),
        _ => DateTime.SpecifyKind(valor, DateTimeKind.Utc)
    };
}
