namespace FluxoCaixa.ConsolidadoDiario.Application.UseCases.SalvarSaldoDiario;

public sealed record SalvarSaldoDiarioRequest(DateTime Data, decimal Saldo, string CorrelationId);