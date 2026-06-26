using FluxoCaixa.ConsolidadoDiario.Domain.Entities;

namespace FluxoCaixa.ConsolidadoDiario.Application.UseCases.ConsultarSaldoDiarioUseCase;


public sealed record ConsultarSaldoResponse(DateTime Data,decimal Saldo)
{
    public static implicit operator ConsultarSaldoResponse(SaldoDiario saldoDiario) => new(saldoDiario.Data, saldoDiario.Saldo);
}
