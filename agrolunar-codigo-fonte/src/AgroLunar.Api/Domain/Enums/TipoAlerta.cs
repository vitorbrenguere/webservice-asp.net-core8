namespace AgroLunar.Api.Domain.Enums;

public enum TipoAlerta
{
    /// <summary>Umidade do solo abaixo do mínimo da cultura (estresse hídrico).</summary>
    UmidadeCritica,

    /// <summary>Umidade acima do máximo (encharcamento e perda de água por drenagem).</summary>
    ExcessoUmidade,

    /// <summary>Temperatura do ar acima do tolerado pela cultura.</summary>
    EstresseTermico,

    /// <summary>ESG: consumo de água acima de 120% da irrigação convencional.</summary>
    ConsumoExcessivo,

    /// <summary>ESG: irrigação realizada em dia de chuva significativa (desperdício).</summary>
    IrrigacaoDesnecessaria
}
