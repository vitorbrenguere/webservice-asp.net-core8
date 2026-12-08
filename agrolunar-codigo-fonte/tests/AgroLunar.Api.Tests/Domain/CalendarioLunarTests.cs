using AgroLunar.Api.Domain.Agronomia;

namespace AgroLunar.Api.Tests.Domain;

public class CalendarioLunarTests
{
    // Datas de referência astronômicas (UTC)
    [Theory]
    [InlineData("2024-01-11T11:57:00Z", FaseLunar.LuaNova)]
    [InlineData("2024-01-25T17:54:00Z", FaseLunar.LuaCheia)]
    [InlineData("2024-01-18T03:53:00Z", FaseLunar.QuartoCrescente)]
    [InlineData("2024-02-02T23:18:00Z", FaseLunar.QuartoMinguante)]
    [InlineData("2026-01-03T10:03:00Z", FaseLunar.LuaCheia)]
    public void Calcular_EventosConhecidos_RetornaFaseCorreta(string momento, FaseLunar esperada)
    {
        var info = CalendarioLunar.Calcular(DateTime.Parse(momento).ToUniversalTime());

        Assert.Equal(esperada, info.Fase);
    }

    [Fact]
    public void Calcular_LuaCheia_IluminacaoProximaDe100()
    {
        var info = CalendarioLunar.Calcular(new DateTime(2024, 1, 25, 17, 54, 0, DateTimeKind.Utc));

        Assert.InRange(info.IluminacaoPercentual, 97, 100);
    }

    [Fact]
    public void Calcular_DoisDiasAposLuaNova_FaseTradicionalNovaEProximaCheiaEmCercaDe13Dias()
    {
        var momento = new DateTime(2024, 1, 13, 12, 0, 0, DateTimeKind.Utc);

        var info = CalendarioLunar.Calcular(momento);

        Assert.Equal(FaseLunarTradicional.Nova, info.FaseTradicional);
        Assert.InRange(info.ProximaLuaCheia.DayNumber - DateOnly.FromDateTime(momento).DayNumber, 11, 14);
    }

    [Fact]
    public void Calcular_EhDeterministico()
    {
        var momento = new DateTime(2026, 12, 7, 0, 0, 0, DateTimeKind.Utc);

        Assert.Equal(CalendarioLunar.Calcular(momento), CalendarioLunar.Calcular(momento));
    }
}
