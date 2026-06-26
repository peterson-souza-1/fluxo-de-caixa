using MassTransit;

namespace FluxoCaixa.Lancamento.Api.Common.Behaviors.MessageBus;

public static class MessageBusConfiguration
{
    public static IServiceCollection AddMessageBus(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMassTransit(x =>
        {
            x.UsingRabbitMq((context, cfg) =>
            {
                var rabbitMqUri = configuration.GetConnectionString("RabbitMq") ?? "rabbitmq://localhost";
                cfg.Host(rabbitMqUri);
                cfg.ConfigureEndpoints(context);
            });
        });

        services.AddScoped<IMessageBus, MessageBusPublisher>();
        return services;
    }
}

public interface IMessageBus
{
    Task PublishAsync<T>(T message, CancellationToken cancellationToken) where T : class;
}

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
