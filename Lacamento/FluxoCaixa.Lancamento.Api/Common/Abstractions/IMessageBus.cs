namespace FluxoCaixa.Lancamento.Api.Common.Abstractions;

public interface IMessageBus
{
    Task PublishAsync<T>(T message, CancellationToken cancellationToken) where T : class;
}
