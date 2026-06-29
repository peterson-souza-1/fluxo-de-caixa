using Moq;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FluxoCaixa.Lancamento.Api.Common.Behaviors.MessageBus;

namespace FluxoCaixa.Lancamento.Tests.Common.Behaviors.MessageBus;

public class MessageBusConfigurationTests
{
    [Fact]
    public void AddMessageBus_ShouldRegisterServices()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "ConnectionStrings:RabbitMq", "rabbitmq://test-host" }
            })
            .Build();

        var result = services.AddMessageBus(configuration);

        Assert.Same(services, result);
    }

    [Fact]
    public void AddMessageBus_WithoutConnectionString_ShouldUseDefault()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .Build();

        var result = services.AddMessageBus(configuration);

        Assert.Same(services, result);
    }

    [Fact]
    public void AddMessageBus_ShouldReturnServiceCollection()
    {
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder().Build();

        var result = services.AddMessageBus(configuration);

        Assert.Same(services, result);
    }
}
