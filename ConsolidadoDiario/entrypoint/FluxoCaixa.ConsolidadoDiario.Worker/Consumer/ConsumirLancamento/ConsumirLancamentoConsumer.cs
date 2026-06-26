using FluxoCaixa.Lancamento.Api.Feature.CriarLancamento;
using MassTransit;

namespace FluxoCaixa.ConsolidadoDiario.Worker.Consumer.ConsumirLancamento;

public class ConsumirLancamentoConsumer : IConsumer<LancamentoCriadoEvent>
{
    private readonly ILogger<ConsumirLancamentoConsumer> _logger;

    public ConsumirLancamentoConsumer(ILogger<ConsumirLancamentoConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<LancamentoCriadoEvent> context)
    {
        var mensagem = context.Message;
        var lancamento = new LancamentoConsumido
        {
            Id = mensagem.Id,
            CorrelationId = mensagem.CorrelationId,
            Valor = mensagem.Valor,
            Tipo = mensagem.Tipo,
            Descricao = mensagem.Descricao,
            DataCriacao = mensagem.DataCriacao
        };

        _logger.LogInformation(
            "Lancamento recebido: Id={Id}, CorrelationId={CorrelationId}, Valor={Valor}, Tipo={Tipo}, Descricao={Descricao}, DataCriacao={DataCriacao}",
            lancamento.Id,
            lancamento.CorrelationId,
            lancamento.Valor,
            lancamento.Tipo,
            lancamento.Descricao,
            lancamento.DataCriacao);

        return Task.CompletedTask;
    }
}
