namespace FluxoCaixa.Lancamento.Api.Common.Domain;

public class LancamentoDomain
{
    public Guid Id { get; private set; }
    public string CorrelationId { get; private set; } = string.Empty;
    public decimal Valor { get; private set; }
    public string Tipo { get; private set; } = string.Empty;
    public string Descricao { get; private set; } = string.Empty;
    public DateTime DataCriacao { get; private set; }

    private LancamentoDomain()
    {
    }

    public static LancamentoDomain Criar(string correlationId, decimal valor, string tipo, string descricao, DateTime data)
    {
        var normalizedTipo = tipo?.Trim() ?? string.Empty;
        var normalizedValor = normalizedTipo.Equals("SAIDA", StringComparison.OrdinalIgnoreCase)
            ? -Math.Abs(valor)
            : Math.Abs(valor);

        return new LancamentoDomain
        {
            Id = Guid.NewGuid(),
            CorrelationId = correlationId ?? string.Empty,
            Valor = normalizedValor,
            Tipo = normalizedTipo,
            Descricao = descricao ?? string.Empty,
            DataCriacao = data
        };
    }
}
