using FluxoCaixa.ConsolidadoDiario.Domain.Entities;

namespace FluxoCaixa.ConsolidadoDiario.Domain.Repository;

public interface IConsolidadoDiarioRepository
{
    Task<SaldoDiario?> GetSaldoDiarioAsync(DateTime data, CancellationToken cancellationToken);
    Task SaveSaldoDiarioAsync(SaldoDiario saldoDiario, CancellationToken cancellationToken);

    Task<SaldoDiario?> GetUltimoSaldoDiarioAsync(CancellationToken cancellationToken);
    Task<IEnumerable<SaldoDiario>> ConsultarPorPeriodo(DateTime dataInicio, DateTime dataFim);
    Task<bool> CriarLockAsync(string correlationId, TimeSpan expiration);
    Task RemoverLock(string correlationId);
}