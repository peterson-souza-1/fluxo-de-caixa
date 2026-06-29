
using FluxoCaixa.ConsolidadoDiario.Application.UseCases.SalvarSaldoDiario;
using FluxoCaixa.ConsolidadoDiario.Domain.Repository;
using LancamentoCriado;
using MassTransit;

namespace FluxoCaixa.ConsolidadoDiario.Worker.Consumer.ConsumirLancamento;

public class ConsumirLancamentoConsumer : IConsumer<LancamentoCriadoEvent>
{
    private readonly ILogger<ConsumirLancamentoConsumer> _logger;
    private readonly SalvarSaldoDiarioUseCase _salvarSaldoUseCase;
    private readonly IConsolidadoDiarioRepository _consolidadoDiarioRepository;
    public ConsumirLancamentoConsumer(ILogger<ConsumirLancamentoConsumer> logger, SalvarSaldoDiarioUseCase salvarSaldoUseCase, IConsolidadoDiarioRepository consolidadoDiarioRepository )
    {
        _logger = logger;
        _salvarSaldoUseCase = salvarSaldoUseCase;
        _consolidadoDiarioRepository = consolidadoDiarioRepository;
    }

    public async Task Consume(ConsumeContext<LancamentoCriadoEvent> context)
    {
        var mensagem = context.Message;

        _logger.LogInformation(
            "Lancamento recebido: Id={Id}, CorrelationId={CorrelationId}, Valor={Valor}, Tipo={Tipo}, Descricao={Descricao}, DataCriacao={DataCriacao}",
            mensagem.Id,
            mensagem.CorrelationId,
            mensagem.Valor,
            mensagem.Tipo,
            mensagem.Descricao,
            mensagem.DataCriacao);

        if(!await _consolidadoDiarioRepository.CriarLockAsync(mensagem.CorrelationId, TimeSpan.FromMinutes(5)))
        {
            _logger.LogWarning("Não foi possível criar o lock {CorrelationId}", mensagem.CorrelationId);
            return;
        }

        var request = new SalvarSaldoDiarioRequest(mensagem.DataCriacao.Date, mensagem.Valor, mensagem.CorrelationId.ToString());

        await _salvarSaldoUseCase.ExecuteAsync(request, context.CancellationToken);

        _logger.LogInformation("Solicitação de consolidação enviada para o dia {Data}", request.Data.ToShortDateString());
        await _consolidadoDiarioRepository.RemoverLock(mensagem.CorrelationId);
        }
}
