namespace FluxoCaixa.Lancamento.Api.Feature.CriarLancamento;

public record CriarLancamentoRequest(
    string CorrelationId,
    decimal Valor,
    string Tipo,
    string Descricao);

public record CriarLancamentoResponse(
    Guid Id,
    string CorrelationId,
    decimal Valor,
    string Tipo);

public record LancamentoCriadoEvent(
    Guid Id,
    string CorrelationId,
    decimal Valor,
    string Tipo,
    string Descricao,
    DateTime DataCriacao);
