using System.ComponentModel.DataAnnotations;
using AgroLunar.Api.Domain;

namespace AgroLunar.Api.ViewModels;

public sealed class LeituraListarQuery : PaginacaoQuery, IValidatableObject
{
    /// <summary>Início do período (UTC, inclusive).</summary>
    public DateTime? De { get; init; }

    /// <summary>Fim do período (UTC, inclusive).</summary>
    public DateTime? Ate { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (De.HasValue && Ate.HasValue && De > Ate)
            yield return new ValidationResult("'De' deve ser anterior ou igual a 'Ate'.", new[] { nameof(De), nameof(Ate) });
    }
}

public sealed class RegistrarLeituraRequest : IValidatableObject
{
    /// <summary>Momento da medição (UTC). Se omitido, usa o horário do servidor.</summary>
    public DateTime? DataHora { get; init; }

    [Range(0, 100, ErrorMessage = "A umidade do solo deve estar entre 0 e 100%.")]
    public double UmidadeSolo { get; init; }

    [Range(-20, 60, ErrorMessage = "A temperatura do ar deve estar entre -20 e 60 °C.")]
    public double TemperaturaAr { get; init; }

    [Range(0, 500, ErrorMessage = "A precipitação deve estar entre 0 e 500 mm.")]
    public double PrecipitacaoMm { get; init; }

    [Range(0, 1_000_000_000, ErrorMessage = "O consumo de água deve estar entre 0 e 1 bilhão de litros.")]
    public double ConsumoAguaLitros { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        var relogio = validationContext.GetService<TimeProvider>() ?? TimeProvider.System;

        // Tolerância de 5 minutos para diferença de relógio entre o sensor e o servidor.
        if (DataHora.HasValue && DataHora.Value.ComoUtc() > relogio.GetUtcNow().UtcDateTime.AddMinutes(5))
            yield return new ValidationResult("A data da leitura não pode estar no futuro.", new[] { nameof(DataHora) });
    }
}

public sealed class LeituraResponse
{
    public long Id { get; init; }
    public int TalhaoId { get; init; }
    public DateTime DataHora { get; init; }
    public double UmidadeSolo { get; init; }
    public double TemperaturaAr { get; init; }
    public double PrecipitacaoMm { get; init; }
    public double ConsumoAguaLitros { get; init; }
}
