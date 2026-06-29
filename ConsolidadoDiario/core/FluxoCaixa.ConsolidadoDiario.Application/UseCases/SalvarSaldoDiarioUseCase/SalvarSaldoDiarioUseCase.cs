using FluxoCaixa.ConsolidadoDiario.Domain.Entities;
using FluxoCaixa.ConsolidadoDiario.Domain.Repository;

namespace FluxoCaixa.ConsolidadoDiario.Application.UseCases.SalvarSaldoDiario;

public sealed class SalvarSaldoDiarioUseCase
{
    private readonly IConsolidadoDiarioRepository _repository;

    public SalvarSaldoDiarioUseCase(IConsolidadoDiarioRepository repository)
    {
        _repository = repository;
    }

    public async Task ExecuteAsync(SalvarSaldoDiarioRequest request, CancellationToken cancellationToken)
    {
        var ultimoSaldo = await _repository.GetSaldoDiarioAsync(request.Data, cancellationToken);

        var saldoDiario = SaldoDiario.CriarComBaseNoLancamento(
            ultimoSaldo, request.Saldo, request.Data, request.CorrelationId);
 
        await _repository.SaveSaldoDiarioAsync(saldoDiario, cancellationToken);
    }
}