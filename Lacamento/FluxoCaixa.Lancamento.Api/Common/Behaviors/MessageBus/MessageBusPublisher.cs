
using FluxoCaixa.Lancamento.Api.Common.Abstractions;
using MassTransit;

namespace FluxoCaixa.Lancamento.Api.Common.Behaviors.MessageBus;

public class MessageBusPublisher : IMessageBus
{
    private readonly IPublishEndpoint _publishEndpoint;

    public MessageBusPublisher(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public async Task PublishAsync<T>(T message, CancellationToken cancellationToken) where T : class
    {
        await _publishEndpoint.Publish(message, cancellationToken);
    }
}
