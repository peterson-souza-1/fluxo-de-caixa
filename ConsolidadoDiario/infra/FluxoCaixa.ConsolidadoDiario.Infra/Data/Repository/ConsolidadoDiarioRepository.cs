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

    public async Task<SaldoDiario?> GetSaldoDiarioAsync(DateTime data, CancellationToken cancellationToken)
    {
        var start = data.Date;
        var end = start.AddDays(1);
        return await _context.SaldosDiarios
            .Where(x => x.Data >= start && x.Data < end)
            .OrderByDescending(x => x.TimeStamp)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task SaveSaldoDiarioAsync(SaldoDiario saldoDiario, CancellationToken cancellationToken)
    {
        var db = _redis.GetDatabase();
        var lockKey = $"lock:saldo:{saldoDiario.Data:yyyyMMdd}";
        var lockValue = Guid.NewGuid().ToString();

        var acquired = await db.StringSetAsync(lockKey, lockValue, TimeSpan.FromSeconds(30), When.NotExists);
        if (!acquired)
            throw new InvalidOperationException("Não foi possível adquirir o lock para salvar o saldo.");

        try
        {
            // Append-only: always insert a new record (do not update existing Saldo)
            _context.SaldosDiarios.Add(saldoDiario);
            await _context.SaveChangesAsync(cancellationToken);

            // Publish event via Redis Pub/Sub (optional)
            var channel = new RedisChannel("saldodiario:salvo", RedisChannel.PatternMode.Literal);
            await db.PublishAsync(channel, System.Text.Json.JsonSerializer.Serialize(saldoDiario));
        }
        finally
        {
            var script = @"
if redis.call('get', KEYS[1]) == ARGV[1] then
    return redis.call('del', KEYS[1])
else
    return 0
end";

            await db.ScriptEvaluateAsync(script, new RedisKey[] { lockKey }, new RedisValue[] { lockValue });
        }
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
}
