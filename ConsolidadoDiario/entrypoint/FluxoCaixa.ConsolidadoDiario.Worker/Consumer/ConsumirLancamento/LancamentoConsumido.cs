namespace FluxoCaixa.ConsolidadoDiario.Worker.Consumer.ConsumirLancamento;

public class LancamentoConsumido
{
    public Guid Id { get; init; }
    public string CorrelationId { get; init; } = string.Empty;
    public decimal Valor { get; init; }
    public string Tipo { get; init; } = string.Empty;
    public string Descricao { get; init; } = string.Empty;
    public DateTime DataCriacao { get; init; }
}
