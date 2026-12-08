using System.ComponentModel.DataAnnotations;

namespace AgroLunar.Api.ViewModels;

public sealed class TalhaoListarQuery : PaginacaoQuery
{
    /// <summary>Filtra pela cultura exata (ex.: Soja).</summary>
    [StringLength(60)]
    public string? Cultura { get; init; }

    /// <summary>Busca parcial no nome do talhão.</summary>
    [StringLength(100)]
    public string? Busca { get; init; }
}

/// <summary>Dados de entrada para criar ou atualizar um talhão.</summary>
public sealed class TalhaoRequest
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, MinimumLength = 2)]
    public string Nome { get; init; } = string.Empty;

    [Required(ErrorMessage = "A cultura é obrigatória.")]
    [StringLength(60, MinimumLength = 2)]
    public string Cultura { get; init; } = string.Empty;

    [Range(0.01, 100_000, ErrorMessage = "A área deve estar entre 0,01 e 100.000 hectares.")]
    public double AreaHectares { get; init; }

    [Range(-90, 90, ErrorMessage = "Latitude deve estar entre -90 e 90.")]
    public double Latitude { get; init; }

    [Range(-180, 180, ErrorMessage = "Longitude deve estar entre -180 e 180.")]
    public double Longitude { get; init; }

    [StringLength(60)]
    public string? TipoSolo { get; init; }

    /// <summary>
    /// Opcional. Só Admin/Agrônomo podem cadastrar talhões para outro usuário;
    /// se omitido, o dono é o usuário autenticado.
    /// </summary>
    [Range(1, int.MaxValue)]
    public int? ProprietarioId { get; init; }
}

public sealed class TalhaoResponse
{
    public int Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public string Cultura { get; init; } = string.Empty;
    public double AreaHectares { get; init; }
    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public string? TipoSolo { get; init; }
    public int ProprietarioId { get; init; }
    public DateTime CriadoEm { get; init; }
}
