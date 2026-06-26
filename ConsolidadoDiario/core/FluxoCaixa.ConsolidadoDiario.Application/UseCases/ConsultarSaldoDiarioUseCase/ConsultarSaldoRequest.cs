namespace FluxoCaixa.ConsolidadoDiario.Application.UseCases.ConsultarSaldoDiarioUseCase;

public sealed class ConsultarSaldoRequest
{
    public DateTime DataInicio { get; set; } = DateTime.UtcNow;
    public DateTime DataFim { get; set; } = DateTime.UtcNow;
}