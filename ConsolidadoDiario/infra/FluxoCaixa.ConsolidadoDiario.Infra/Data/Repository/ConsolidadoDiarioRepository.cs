using FluxoCaixa.ConsolidadoDiario.Domain.Entities;
using FluxoCaixa.ConsolidadoDiario.Domain.Repository;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;

namespace FluxoCaixa.ConsolidadoDiario.Infra.Data.Repository;

public class ConsolidadoDiarioRepository : IConsolidadoDiarioRepository
{
    private readonly ConsolidadoDiarioDbContext _context;
    private readonly IConnectionMultiplexer _redis;

    public ConsolidadoDiarioRepository(ConsolidadoDiarioDbContext context, IConnectionMultiplexer redis)
    {
        _context = context;
        _redis = redis;
    }

    public Task<SaldoDiario?> GetSaldoDiarioAsync(DateTime data, CancellationToken cancellationToken)
    {
        return  _context.SaldosDiarios
            .Where(x => x.Data == data.Date)
            .OrderByDescending(x => x.TimeStamp)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task SaveSaldoDiarioAsync(SaldoDiario saldoDiario, CancellationToken cancellationToken)
    {
        _context.SaldosDiarios.Add(saldoDiario);
        await _context.SaveChangesAsync(cancellationToken);
     }

    public async Task<SaldoDiario?> GetUltimoSaldoDiarioAsync(CancellationToken cancellationToken)
    {
        return await _context.SaldosDiarios.OrderByDescending(x => x.TimeStamp).FirstOrDefaultAsync(cancellationToken);
    }
        public async Task<IEnumerable<SaldoDiario>> ConsultarPorPeriodo(DateTime dataInicio, DateTime dataFim)
    {
        // Return latest record per day (group by date and pick max TimeStamp)
        var items = await _context.SaldosDiarios
            .Where(x => x.Data >= dataInicio && x.Data <= dataFim)
            .GroupBy(x => new { x.Data.Year, x.Data.Month, x.Data.Day })
            .Select(g => g.OrderByDescending(x => x.TimeStamp).First())
            .ToListAsync();

        return items;
    }

    public Task<bool> CriarLockAsync(string correlationId, TimeSpan expiration)
    {
        var db = _redis.GetDatabase();
        var lockKey = $"lock:saldo:{correlationId}";
        var lockValue = Guid.NewGuid().ToString();
        return db.StringSetAsync(lockKey, lockValue, expiration, When.NotExists);
    }

    public Task RemoverLock(string correlationId)
    {
        var db = _redis.GetDatabase();
        var lockKey = $"lock:saldo:{correlationId}";
        return db.KeyDeleteAsync(lockKey);
    }
}
