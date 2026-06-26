using FluxoCaixa.Lancamento.Api.Common.Abstractions;
using FluxoCaixa.Lancamento.Api.Common.Data;
using FluxoCaixa.Lancamento.Api.Common.Domain;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace FluxoCaixa.Lancamento.Api.Common.Infrastructure;

public class LancamentoStorage : ILancamentoStorage
{
    private readonly LancamentoDbContext _dbContext;
    private readonly IConnectionMultiplexer _redis;

    public LancamentoStorage(LancamentoDbContext dbContext, IConnectionMultiplexer redis)
    {
        _dbContext = dbContext;
        _redis = redis;
    }

    public async Task<bool> TryAcquireLockAsync(string lockKey, TimeSpan timeout, CancellationToken cancellationToken)
    {
        var db = _redis.GetDatabase();
        return await db.StringSetAsync(lockKey, Guid.NewGuid().ToString(), timeout, When.NotExists);
    }

    public async Task ReleaseLockAsync(string lockKey)
    {
        var db = _redis.GetDatabase();
        await db.KeyDeleteAsync(lockKey);
    }

    public async Task<bool> CheckIdempotencyAsync(string correlationId)
    {
        return await _dbContext.Lancamentos.AnyAsync(x => x.CorrelationId == correlationId, CancellationToken.None);
    }

    public async Task SaveLancamentoAsync(LancamentoDomain entity, CancellationToken cancellationToken)
    {
        _dbContext.Lancamentos.Add(entity);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
