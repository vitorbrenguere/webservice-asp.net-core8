using System.ComponentModel.DataAnnotations;
using AgroLunar.Api.Domain.Entities;
using AgroLunar.Api.Domain.Enums;

namespace AgroLunar.Api.ViewModels;

public sealed class AlertaListarQuery : PaginacaoQuery
{
    [Range(1, int.MaxValue)]
    public int? TalhaoId { get; init; }

    public TipoAlerta? Tipo { get; init; }
    public NivelPrioridade? Severidade { get; init; }

    /// <summary>false = só abertos; true = só resolvidos; omitido = todos.</summary>
    public bool? Resolvido { get; init; }
}

public sealed class ResolverAlertaRequest
{
    /// <summary>O que foi feito para tratar o alerta (ex.: "Irrigação ajustada para 8 mm").</summary>
    [StringLength(500, ErrorMessage = "A observação deve ter no máximo 500 caracteres.")]
    public string? Observacao { get; init; }
}

public sealed class AlertaResponse
{
    public long Id { get; init; }
    public int TalhaoId { get; init; }
    public string? NomeTalhao { get; init; }
    public long? LeituraSensorId { get; init; }
    public TipoAlerta Tipo { get; init; }
    public NivelPrioridade Severidade { get; init; }
    public string Mensagem { get; init; } = string.Empty;
    public double ValorMedido { get; init; }
    public double ValorLimite { get; init; }
    public DateTime CriadoEm { get; init; }
    public bool Resolvido { get; init; }
    public DateTime? ResolvidoEm { get; init; }
    public int? ResolvidoPorId { get; init; }
    public string? ObservacaoResolucao { get; init; }

    public static AlertaResponse De(Alerta a) => De(a, a.Talhao?.Nome);

    /// <summary>Usado quando o nome do talhão já está em memória e a navegação não foi carregada.</summary>
    public static AlertaResponse De(Alerta a, string? nomeTalhao) => new()
    {
        Id = a.Id,
        TalhaoId = a.TalhaoId,
        NomeTalhao = nomeTalhao,
        LeituraSensorId = a.LeituraSensorId,
        Tipo = a.Tipo,
        Severidade = a.Severidade,
        Mensagem = a.Mensagem,
        ValorMedido = a.ValorMedido,
        ValorLimite = a.ValorLimite,
        CriadoEm = a.CriadoEm,
        Resolvido = a.Resolvido,
        ResolvidoEm = a.ResolvidoEm,
        ResolvidoPorId = a.ResolvidoPorId,
        ObservacaoResolucao = a.ObservacaoResolucao
    };
}

public sealed class ResumoAlertasResponse
{
    public int TotalAbertos { get; init; }
    public int TalhoesAfetados { get; init; }
    public required IReadOnlyDictionary<NivelPrioridade, int> PorSeveridade { get; init; }
    public required IReadOnlyDictionary<TipoAlerta, int> PorTipo { get; init; }
}

/// <summary>Resposta do registro de leitura: a leitura gravada e os alertas que ela disparou.</summary>
public sealed class LeituraRegistradaResponse
{
    public required LeituraResponse Leitura { get; init; }
    public required IReadOnlyList<AlertaResponse> AlertasGerados { get; init; }

    /// <summary>Alertas que já estavam abertos e tiveram a severidade elevada por esta leitura.</summary>
    public required IReadOnlyList<AlertaResponse> AlertasEscalonados { get; init; }
}
