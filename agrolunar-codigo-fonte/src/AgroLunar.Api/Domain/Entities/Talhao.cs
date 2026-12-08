namespace AgroLunar.Api.Domain.Entities;

/// <summary>Área de cultivo delimitada dentro de uma propriedade rural.</summary>
public class Talhao
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Cultura { get; set; } = string.Empty;
    public double AreaHectares { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? TipoSolo { get; set; }
    public DateTime CriadoEm { get; set; }

    public int ProprietarioId { get; set; }
    public Usuario? Proprietario { get; set; }

    public ICollection<LeituraSensor> Leituras { get; set; } = new List<LeituraSensor>();
}
