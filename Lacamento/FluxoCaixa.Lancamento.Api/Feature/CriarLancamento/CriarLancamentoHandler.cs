using FluxoCaixa.Lancamento.Api.Common;
using FluxoCaixa.Lancamento.Api.Common.Abstractions;
using FluxoCaixa.Lancamento.Api.Common.Domain;
using LancamentoCriado;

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
            request.Descricao,
            request.DataCriacao);

        await _storage.SaveLancamentoAsync(entity, cancellationToken);

        var @event = new LancamentoCriadoEvent(
            entity.Id,
            entity.CorrelationId,
            entity.Valor,
            entity.Tipo,
            entity.Descricao,
            entity.DataCriacao);

        await _messageBus.PublishAsync(@event, cancellationToken);

        var response = new CriarLancamentoResponse(entity.CorrelationId);
        return Result<CriarLancamentoResponse>.Ok(response);
    }

    private static Result<CriarLancamentoResponse>? ValidateRequest(CriarLancamentoRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.CorrelationId))
            return Result<CriarLancamentoResponse>.Fail("CorrelationId não pode estar em branco", ResultStatus.ValidationError);

        if (request.Valor <= 0)
            return Result<CriarLancamentoResponse>.Fail("Valor deve ser maior que zero", ResultStatus.ValidationError);

        if(request.Tipo is null || !request.Tipo.Equals("entrada", StringComparison.OrdinalIgnoreCase) && !request.Tipo.Equals("saida", StringComparison.OrdinalIgnoreCase))
            return Result<CriarLancamentoResponse>.Fail("Tipo deve ser 'entrada' ou 'saida", ResultStatus.ValidationError);
        return null;
    }
}
