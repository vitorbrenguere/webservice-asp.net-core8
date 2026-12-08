namespace AgroLunar.Api.Domain.Entities;

/// <summary>Leitura enviada por um sensor IoT instalado no talhão.</summary>
public class LeituraSensor
{
    public long Id { get; set; }
    public int TalhaoId { get; set; }
    public Talhao? Talhao { get; set; }

    /// <summary>Momento da medição, sempre em UTC.</summary>
    public DateTime DataHora { get; set; }

    /// <summary>Umidade volumétrica do solo (%).</summary>
    public double UmidadeSolo { get; set; }

    /// <summary>Temperatura do ar (°C).</summary>
    public double TemperaturaAr { get; set; }

    /// <summary>Precipitação acumulada desde a leitura anterior (mm).</summary>
    public double PrecipitacaoMm { get; set; }

    /// <summary>Água consumida pela irrigação desde a leitura anterior (litros). Base dos indicadores ESG.</summary>
    public double ConsumoAguaLitros { get; set; }
}
