using AgroLunar.Api.Data.Seed;
using AgroLunar.Api.Domain.Agronomia;
using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.Domain.Enums;

namespace AgroLunar.Api.Tests.Domain;

public class MotorIrrigacaoTests
{
    // Soja: mínima 25%, ideal 35%, máxima 45%, Kc 1,05, raízes 300 mm, convencional 6 mm/dia
    private static readonly CulturaParametro Soja = DadosIniciais.CulturasParametros.Single(c => c.Cultura == "Soja");

    private static ResultadoIrrigacao Calcular(double umidade, double chuva48h = 0, double et0 = 4.5, double area = 2) =>
        MotorIrrigacao.Calcular(new EntradaIrrigacao(Soja, umidade, area, chuva48h, et0));

    [Fact]
    public void DeficitSemChuva_IrrigarHojeComLaminaDoBalancoHidrico()
    {
        var r = Calcular(umidade: 33);

        // déficit = (35 − 33)% × 300 mm = 6 mm; ETc = 4,5 × 1,05 = 4,725 mm; total ≈ 10,7 mm
        Assert.Equal(DecisaoIrrigacao.IrrigarHoje, r.Decisao);
        Assert.Equal(NivelPrioridade.Media, r.Prioridade);
        Assert.Equal(10.7, r.LaminaMm);
        Assert.Equal(214_500, r.VolumeLitros); // 10,725 mm × 10.000 L × 2 ha
    }

    [Fact]
    public void DeficitCobertoPelaChuvaPrevista_AdiarIrrigacaoSemConsumo()
    {
        var r = Calcular(umidade: 33, chuva48h: 20); // chuva efetiva 16 mm > 10,7 mm

        Assert.Equal(DecisaoIrrigacao.AdiarIrrigacao, r.Decisao);
        Assert.Equal(0, r.VolumeLitros);
        Assert.Equal(120_000, r.EconomiaLitros); // tudo o que o convencional gastaria (6 mm × 2 ha)
        Assert.Equal(100, r.EconomiaPercentual);
    }

    [Fact]
    public void UmidadeAbaixoDoMinimo_IrrigarAgoraMesmoComChuvaPrevista()
    {
        var r = Calcular(umidade: 20, chuva48h: 50);

        Assert.Equal(DecisaoIrrigacao.IrrigarAgora, r.Decisao);
        Assert.Equal(NivelPrioridade.Alta, r.Prioridade);
        Assert.True(r.LaminaMm >= 12); // ao menos sair da zona crítica: (25 − 20)% × 300 = 15 mm, limitado a 12
    }

    [Theory]
    [InlineData(38)] // faixa adequada
    [InlineData(50)] // encharcado
    public void UmidadeAdequadaOuExcessiva_NaoIrrigar(double umidade)
    {
        var r = Calcular(umidade);

        Assert.Equal(DecisaoIrrigacao.NaoIrrigar, r.Decisao);
        Assert.Equal(0, r.LaminaMm);
        Assert.NotEmpty(r.Justificativas);
    }

    [Fact]
    public void LaminaNuncaUltrapassaOMaximoDiario()
    {
        var r = Calcular(umidade: 26, et0: 9);

        Assert.Equal(MotorIrrigacao.LaminaMaximaDiariaMm, r.LaminaMm);
        Assert.Contains(r.Justificativas, j => j.Contains("limitada"));
    }
}
