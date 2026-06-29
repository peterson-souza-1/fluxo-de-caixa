namespace LancamentoCriado;
public record LancamentoCriadoEvent(
    Guid Id,
    string CorrelationId,
    decimal Valor,
    string Tipo,
    string Descricao,
    DateTime DataCriacao);
