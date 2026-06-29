namespace FluxoCaixa.ConsolidadoDiario.Domain.Entities;

public class SaldoDiario
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public DateTime Data { get; private set; }
    public decimal Saldo { get; private set; }
    public string CorrelationId { get; private set; } = string.Empty;

    public DateTime DataCriacao { get; private set; } = DateTime.UtcNow;

    public long TimeStamp {get; private set; } = DateTime.UtcNow.Ticks;

    private SaldoDiario(DateTime data, decimal saldo, string correlationId)
    {
        Data = data;
        Saldo = saldo;
        CorrelationId = correlationId;
    }
    public static SaldoDiario CriarComBaseNoLancamento(SaldoDiario? ultimoSaldo, decimal valorLancamento, DateTime data, string correlationId)
    {
        var saldoAnterior = ultimoSaldo?.Saldo ?? 0m;
        var novoSaldo = saldoAnterior + valorLancamento;

        return new SaldoDiario(data, novoSaldo, correlationId.ToString());
    }
}