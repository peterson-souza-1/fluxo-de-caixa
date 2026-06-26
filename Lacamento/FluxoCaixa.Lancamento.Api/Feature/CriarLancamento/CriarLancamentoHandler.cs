using FluxoCaixa.Lancamento.Api.Common;
using FluxoCaixa.Lancamento.Api.Common.Abstractions;
using FluxoCaixa.Lancamento.Api.Common.Domain;

namespace FluxoCaixa.Lancamento.Api.Feature.CriarLancamento;

public class CriarLancamentoHandler
{
    private readonly ILancamentoStorage _storage;
    private readonly IMessageBus _messageBus;

    public CriarLancamentoHandler(ILancamentoStorage storage, IMessageBus messageBus)
    {
        _storage = storage;
        _messageBus = messageBus;
    }

    public async Task<Result<CriarLancamentoResponse>> ExecuteAsync(
        CriarLancamentoRequest request,
        CancellationToken cancellationToken)
    {
        var validationError = ValidateRequest(request);
        if (validationError is not null)
            return validationError;

        var entity = LancamentoDomain.Criar(
            request.CorrelationId,
            request.Valor,
            request.Tipo,
            request.Descricao);

        await _storage.SaveLancamentoAsync(entity, cancellationToken);

        var @event = new LancamentoCriadoEvent(
            entity.Id,
            entity.CorrelationId,
            entity.Valor,
            entity.Tipo,
            entity.Descricao,
            entity.DataCriacao);

        await _messageBus.PublishAsync(@event, cancellationToken);

        var response = new CriarLancamentoResponse(entity.Id, entity.CorrelationId, entity.Valor, entity.Tipo);
        return Result<CriarLancamentoResponse>.Ok(response);
    }

    private static Result<CriarLancamentoResponse>? ValidateRequest(CriarLancamentoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CorrelationId))
            return Result<CriarLancamentoResponse>.Fail("CorrelationId cannot be empty", ResultStatus.ValidationError);

        if (request.Valor <= 0)
            return Result<CriarLancamentoResponse>.Fail("Valor must be greater than zero", ResultStatus.ValidationError);

        if (string.IsNullOrWhiteSpace(request.Tipo))
            return Result<CriarLancamentoResponse>.Fail("Tipo cannot be empty", ResultStatus.ValidationError);

        return null;
    }
}
