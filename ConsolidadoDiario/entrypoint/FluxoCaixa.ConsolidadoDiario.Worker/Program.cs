using FluxoCaixa.ConsolidadoDiario.Worker;
using FluxoCaixa.ConsolidadoDiario.Worker.Consumer.ConsumirLancamento;
using MassTransit;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<Worker>();
builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ConsumirLancamentoConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitConfig = builder.Configuration.GetSection("RabbitMQ");
        var host = rabbitConfig["Host"] ?? "localhost";
        var virtualHost = rabbitConfig["VirtualHost"] ?? "/";
        var username = rabbitConfig["Username"] ?? "guest";
        var password = rabbitConfig["Password"] ?? "guest";
        var queueName = rabbitConfig["QueueName"] ?? "consolidado-lancamento";

        cfg.Host(host, virtualHost, h =>
        {
            h.Username(username);
            h.Password(password);
        });

        cfg.UseMessageRetry(r => r.Immediate(3).Ignore<ArgumentException>());

        cfg.UseDelayedRedelivery(r => r.Intervals(TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(15)));

        cfg.ConfigureEndpoints(context);

        cfg.ReceiveEndpoint(queueName, e =>
        {
            e.ConfigureConsumer<ConsumirLancamentoConsumer>(context);
            e.UseMessageRetry(r => r.Incremental(3, TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10)));
            e.SetQueueArgument("x-dead-letter-exchange", $"{queueName}-dlq");
            e.SetQueueArgument("x-dead-letter-routing-key", $"{queueName}-dlq");
        });
    });
});

var host = builder.Build();
host.Run();
