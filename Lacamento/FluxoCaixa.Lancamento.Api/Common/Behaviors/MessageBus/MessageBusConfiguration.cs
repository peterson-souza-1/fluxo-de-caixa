using MassTransit;
using FluxoCaixa.Lancamento.Api.Common.Abstractions;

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
