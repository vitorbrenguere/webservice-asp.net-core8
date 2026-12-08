using AgroLunar.Api.Domain.Entities;

namespace AgroLunar.Api.ViewModels;

/// <summary>
/// Conversão entidade → ViewModel. Feita à mão de propósito: é explícita, fácil de
/// depurar e garante que dados sensíveis (ex.: SenhaHash) nunca saiam na resposta.
/// </summary>
public static class Mapeamentos
{
    public static UsuarioResponse ParaResponse(this Usuario u) => new()
    {
        Id = u.Id,
        Nome = u.Nome,
        Email = u.Email,
        Papel = u.Papel
    };

    public static TalhaoResponse ParaResponse(this Talhao t) => new()
    {
        Id = t.Id,
        Nome = t.Nome,
        Cultura = t.Cultura,
        AreaHectares = t.AreaHectares,
        Latitude = t.Latitude,
        Longitude = t.Longitude,
        TipoSolo = t.TipoSolo,
        ProprietarioId = t.ProprietarioId,
        CriadoEm = t.CriadoEm
    };

    public static LeituraResponse ParaResponse(this LeituraSensor l) => new()
    {
        Id = l.Id,
        TalhaoId = l.TalhaoId,
        DataHora = l.DataHora,
        UmidadeSolo = l.UmidadeSolo,
        TemperaturaAr = l.TemperaturaAr,
        PrecipitacaoMm = l.PrecipitacaoMm,
        ConsumoAguaLitros = l.ConsumoAguaLitros
    };
}
