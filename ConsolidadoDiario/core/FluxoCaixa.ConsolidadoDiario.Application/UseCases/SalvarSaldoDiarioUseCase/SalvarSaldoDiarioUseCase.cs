using FluxoCaixa.ConsolidadoDiario.Domain.Entities;
using FluxoCaixa.ConsolidadoDiario.Domain.Repository;

namespace FluxoCaixa.ConsolidadoDiario.Application.UseCases.SalvarSaldoDiarioUseCase;

public sealed class SalvarSaldoDiarioUseCase
{
    private readonly IConsolidadoDiarioRepository _repository;

    public SalvarSaldoDiarioUseCase(IConsolidadoDiarioRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(SalvarSaldoDiarioRequest request, CancellationToken cancellationToken)
    {
        var ultimoSaldo = await _repository.GetUltimoSaldoDiarioAsync(cancellationToken);

        var saldo = ultimoSaldo != null ? ultimoSaldo.Saldo : 0;

        var saldoDiario = new SaldoDiario(request.Data, saldo + request.Saldo, request.CorrelationId);

        await _repository.SaveSaldoDiarioAsync(saldoDiario, cancellationToken);
    }
}