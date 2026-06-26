using FluxoCaixa.Lancamento.Api.Common.Domain;

namespace FluxoCaixa.Lancamento.Api.Common.Abstractions;

public interface ILancamentoStorage
{
    Task<bool> TryAcquireLockAsync(string lockKey, TimeSpan timeout, CancellationToken cancellationToken);
    Task ReleaseLockAsync(string lockKey);
    Task<bool> CheckIdempotencyAsync(string correlationId);
    Task SaveLancamentoAsync(LancamentoDomain entity, CancellationToken cancellationToken);
}
