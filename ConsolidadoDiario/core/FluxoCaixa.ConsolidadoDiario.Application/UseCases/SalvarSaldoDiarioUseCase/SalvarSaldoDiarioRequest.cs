namespace FluxoCaixa.ConsolidadoDiario.Application.UseCases.SalvarSaldoDiarioUseCase;

public sealed record SalvarSaldoDiarioRequest(DateTime Data, decimal Saldo, string CorrelationId);