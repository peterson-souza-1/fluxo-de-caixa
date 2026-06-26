using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Builder;
using FluxoCaixa.Lancamento.Api.Common.Abstractions;

namespace FluxoCaixa.Lancamento.Api.Feature.CriarLancamento;

public class CriarLancamentoLockFilter : IEndpointFilter
{
    private readonly ILancamentoStorage _storage;

    public CriarLancamentoLockFilter(ILancamentoStorage storage)
    {
        _storage = storage;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        if (context.Arguments.Count == 0 || context.Arguments[0] is not CriarLancamentoRequest request)
            return Results.BadRequest(new { error = "Invalid request" });

        if (string.IsNullOrWhiteSpace(request.CorrelationId))
            return await next(context);

        var lockKey = $"lancamento:{request.CorrelationId}";
        var lockAcquired = await _storage.TryAcquireLockAsync(lockKey, TimeSpan.FromSeconds(30), context.HttpContext.RequestAborted);

        if (!lockAcquired)
            return Results.BadRequest(new { error = "Could not acquire lock for this operation" });

        try
        {
            var isIdempotent = await _storage.CheckIdempotencyAsync(request.CorrelationId);
            if (isIdempotent)
                return Results.Conflict(new { error = "Lancamento already exists for this correlation ID" });

            return await next(context);
        }
        finally
        {
            await _storage.ReleaseLockAsync(lockKey);
        }
    }
}
