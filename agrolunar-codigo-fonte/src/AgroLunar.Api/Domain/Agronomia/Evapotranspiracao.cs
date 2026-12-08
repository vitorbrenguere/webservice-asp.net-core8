namespace AgroLunar.Api.Domain.Agronomia;

public static class Evapotranspiracao
{
    /// <summary>
    /// Estima a evapotranspiração de referência (ET0, mm/dia) pela equação de Hargreaves-Samani:
    /// ET0 = 0,0023 × (Tmédia + 17,8) × √(Tmáx − Tmín) × Ra.
    /// Usada quando não há ET0 da previsão externa. Ra (radiação extraterrestre, em mm/dia
    /// equivalentes) padrão de 15, típico de latitudes tropicais.
    /// </summary>
    public static double EstimarEt0Hargreaves(double temperaturaMedia, double amplitudeTermica = 10, double radiacaoExtraterrestreMm = 15)
    {
        var amplitude = Math.Max(0, amplitudeTermica);
        var et0 = 0.0023 * (temperaturaMedia + 17.8) * Math.Sqrt(amplitude) * radiacaoExtraterrestreMm;
        return Math.Round(Math.Max(0, et0), 2);
    }
}
