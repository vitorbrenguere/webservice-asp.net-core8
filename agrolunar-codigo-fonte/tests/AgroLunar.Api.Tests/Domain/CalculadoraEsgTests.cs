using AgroLunar.Api.Domain.Agronomia;

namespace AgroLunar.Api.Tests.Domain;

public class CalculadoraEsgTests
{
    private static readonly PremissasEsg Premissas = new(EnergiaKwhPorM3: 0.5, FatorEmissaoKgCo2PorKwh: 0.04, CustoEnergiaReaisPorKwh: 1.0);

    [Fact]
    public void Calcular_ConverteEconomiaEmAguaEnergiaCo2ECusto()
    {
        var r = CalculadoraEsg.Calcular(consumoRealLitros: 600_000, consumoConvencionalLitros: 1_000_000, Premissas);

        Assert.Equal(400_000, r.EconomiaLitros);
        Assert.Equal(40, r.EconomiaPercentual);
        Assert.Equal(400, r.AguaEconomizadaM3);
        Assert.Equal(200, r.EnergiaEvitadaKwh);      // 400 m³ × 0,5 kWh
        Assert.Equal(8, r.EmissaoEvitadaKgCo2);      // 200 kWh × 0,04
        Assert.Equal(200, r.CustoEvitadoReais);      // 200 kWh × R$ 1
        Assert.Equal(ClassificacaoEsg.A, r.Classificacao);
    }

    [Theory]
    [InlineData(40, ClassificacaoEsg.A)]
    [InlineData(39.9, ClassificacaoEsg.B)]
    [InlineData(25, ClassificacaoEsg.B)]
    [InlineData(10, ClassificacaoEsg.C)]
    [InlineData(9.9, ClassificacaoEsg.D)]
    [InlineData(-20, ClassificacaoEsg.D)]
    public void Classificar_RespeitaAsFaixas(double percentual, ClassificacaoEsg esperada) =>
        Assert.Equal(esperada, CalculadoraEsg.Classificar(percentual));

    [Fact]
    public void Calcular_ConsumoAcimaDoConvencional_EconomiaNegativa()
    {
        var r = CalculadoraEsg.Calcular(1_200_000, 1_000_000, Premissas);

        Assert.Equal(-200_000, r.EconomiaLitros);
        Assert.Equal(ClassificacaoEsg.D, r.Classificacao);
    }

    [Fact]
    public void Calcular_SemBaseDeComparacao_SemDados() =>
        Assert.Equal(ClassificacaoEsg.SemDados, CalculadoraEsg.Calcular(0, 0, Premissas).Classificacao);
}
