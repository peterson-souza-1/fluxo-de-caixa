namespace FluxoCaixa.Lancamento.Api.Feature.CriarLancamento;

public record CriarLancamentoRequest(
    string CorrelationId,
    decimal Valor,
    string Tipo,
    string Descricao,
    DateTime DataCriacao);

public record CriarLancamentoResponse(string CorrelationId);
