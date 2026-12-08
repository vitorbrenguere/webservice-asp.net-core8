using AgroLunar.Api.Data.Seed;
using AgroLunar.Api.Domain.Agronomia;
using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.Domain.Enums;

namespace AgroLunar.Api.Tests.Domain;

public class RegrasDeAlertaTests
{
    // Soja: umidade 25–45%, temperatura máx. 35 °C, convencional 6 mm/dia
    private static readonly CulturaParametro Soja = DadosIniciais.CulturasParametros.Single(c => c.Cultura == "Soja");

    private static IReadOnlyList<AlertaDetectado> Avaliar(double umidade = 35, double temperatura = 25,
        double chuva = 0, double consumo = 0, double area = 10) =>
        RegrasDeAlerta.Avaliar(new LeituraSensor
        {
            UmidadeSolo = umidade,
            TemperaturaAr = temperatura,
            PrecipitacaoMm = chuva,
            ConsumoAguaLitros = consumo
        }, area, Soja);

    [Fact]
    public void LeituraNormal_NaoGeraAlertas() => Assert.Empty(Avaliar());

    [Theory]
    [InlineData(22, NivelPrioridade.Media)]
    [InlineData(18, NivelPrioridade.Alta)] // mais de 5 pontos abaixo do mínimo
    public void UmidadeAbaixoDoMinimo_GeraUmidadeCriticaComSeveridadeProporcional(double umidade, NivelPrioridade esperada)
    {
        var alerta = Assert.Single(Avaliar(umidade));

        Assert.Equal(TipoAlerta.UmidadeCritica, alerta.Tipo);
        Assert.Equal(esperada, alerta.Severidade);
        Assert.Equal(25, alerta.ValorLimite);
    }

    [Fact]
    public void UmidadeAcimaDoMaximo_GeraExcessoUmidade() =>
        Assert.Equal(TipoAlerta.ExcessoUmidade, Assert.Single(Avaliar(umidade: 50)).Tipo);

    [Fact]
    public void TemperaturaAcimaDoTolerado_GeraEstresseTermico() =>
        Assert.Equal(TipoAlerta.EstresseTermico, Assert.Single(Avaliar(temperatura: 36)).Tipo);

    [Fact]
    public void ConsumoAcimaDe120PorCentoDoConvencional_GeraConsumoExcessivo()
    {
        // Convencional: 6 mm × 10.000 L × 10 ha = 600.000 L; limite de 120% = 720.000 L
        Assert.Empty(Avaliar(consumo: 720_000));
        var alerta = Assert.Single(Avaliar(consumo: 720_001));

        Assert.Equal(TipoAlerta.ConsumoExcessivo, alerta.Tipo);
        Assert.Equal(720_000, alerta.ValorLimite);
    }

    [Fact]
    public void IrrigacaoEmDiaDeChuvaForte_GeraIrrigacaoDesnecessaria()
    {
        Assert.Empty(Avaliar(chuva: 9.9, consumo: 1000));
        Assert.Equal(TipoAlerta.IrrigacaoDesnecessaria, Assert.Single(Avaliar(chuva: 10, consumo: 1000)).Tipo);
    }

    [Fact]
    public void MensagensSaoFormatadasEmPortugues()
    {
        var alerta = Assert.Single(Avaliar(umidade: 22.5));

        Assert.Contains("22,5%", alerta.Mensagem);
    }
}
