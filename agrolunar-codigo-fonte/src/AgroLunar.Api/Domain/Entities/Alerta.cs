using AgroLunar.Api.Domain.Enums;

namespace AgroLunar.Api.Domain.Entities;

/// <summary>Alerta gerado automaticamente a partir de uma leitura de sensor.</summary>
public class Alerta
{
    public long Id { get; set; }

    public int TalhaoId { get; set; }
    public Talhao? Talhao { get; set; }

    /// <summary>Leitura que disparou o alerta.</summary>
    public long? LeituraSensorId { get; set; }
    public LeituraSensor? Leitura { get; set; }

    public TipoAlerta Tipo { get; set; }
    public NivelPrioridade Severidade { get; set; }
    public string Mensagem { get; set; } = string.Empty;
    public double ValorMedido { get; set; }
    public double ValorLimite { get; set; }
    public DateTime CriadoEm { get; set; }

    public bool Resolvido { get; set; }
    public DateTime? ResolvidoEm { get; set; }
    public int? ResolvidoPorId { get; set; }
    public string? ObservacaoResolucao { get; set; }

    public void Resolver(int usuarioId, DateTime quando, string? observacao)
    {
        Resolvido = true;
        ResolvidoEm = quando;
        ResolvidoPorId = usuarioId;
        ObservacaoResolucao = string.IsNullOrWhiteSpace(observacao) ? null : observacao.Trim();
    }

    /// <summary>
    /// Agrava um alerta ainda aberto quando uma nova leitura indica situação pior.
    /// Retorna false se a nova severidade não for maior (nada muda).
    /// </summary>
    public bool Escalonar(NivelPrioridade novaSeveridade, string mensagem, double valorMedido, LeituraSensor leitura)
    {
        if (Resolvido || novaSeveridade <= Severidade)
            return false;

        Severidade = novaSeveridade;
        Mensagem = mensagem;
        ValorMedido = valorMedido;
        Leitura = leitura;
        return true;
    }
}
