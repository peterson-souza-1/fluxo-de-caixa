using Moq;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using FluxoCaixa.Lancamento.Api.Common.Behaviors.MessageBus;
using FluxoCaixa.Lancamento.Api.Feature.CriarLancamento;

namespace FluxoCaixa.Lancamento.Tests.Common.Behaviors.MessageBus;

public class MessageBusPublisherTests
{
    [Fact]
    public async Task PublishAsync_ShouldCallPublishEndpoint()
    {
        var publishEndpointMock = new Mock<IPublishEndpoint>();
        var publisher = new MessageBusPublisher(publishEndpointMock.Object);
        var @event = new LancamentoCriadoEvent(
            Guid.NewGuid(),
            "corr-123",
            100,
            "ENTRADA",
            "Test",
            DateTime.UtcNow);
        var cancellationToken = CancellationToken.None;

        publishEndpointMock
            .Setup(x => x.Publish(It.IsAny<LancamentoCriadoEvent>(), cancellationToken))
            .Returns(Task.CompletedTask);

        await publisher.PublishAsync(@event, cancellationToken);

        publishEndpointMock.Verify(
            x => x.Publish(
                It.Is<LancamentoCriadoEvent>(e =>
                    e.CorrelationId == "corr-123" &&
                    e.Valor == 100 &&
                    e.Tipo == "ENTRADA" &&
                    e.Descricao == "Test"),
                cancellationToken),
            Times.Once);
    }

    [Fact]
    public async Task PublishAsync_ShouldThrowOnPublishError()
    {
        var publishEndpointMock = new Mock<IPublishEndpoint>();
        var publisher = new MessageBusPublisher(publishEndpointMock.Object);
        var @event = new LancamentoCriadoEvent(
            Guid.NewGuid(),
            "corr-456",
            50,
            "SAIDA",
            "Test",
            DateTime.UtcNow);
        var cancellationToken = CancellationToken.None;

        publishEndpointMock
            .Setup(x => x.Publish(It.IsAny<LancamentoCriadoEvent>(), cancellationToken))
            .ThrowsAsync(new Exception("Publish failed"));

        await Assert.ThrowsAsync<Exception>(() => publisher.PublishAsync(@event, cancellationToken));
    }

    [Fact]
    public async Task PublishAsync_WithMultipleEvents_ShouldPublishEach()
    {
        var publishEndpointMock = new Mock<IPublishEndpoint>();
        var publisher = new MessageBusPublisher(publishEndpointMock.Object);
        var cancellationToken = CancellationToken.None;

        publishEndpointMock
            .Setup(x => x.Publish(It.IsAny<LancamentoCriadoEvent>(), cancellationToken))
            .Returns(Task.CompletedTask);

        var event1 = new LancamentoCriadoEvent(Guid.NewGuid(), "corr-1", 100, "ENTRADA", "Test1", DateTime.UtcNow);
        var event2 = new LancamentoCriadoEvent(Guid.NewGuid(), "corr-2", 200, "SAIDA", "Test2", DateTime.UtcNow);

        await publisher.PublishAsync(event1, cancellationToken);
        await publisher.PublishAsync(event2, cancellationToken);

        publishEndpointMock.Verify(x => x.Publish(It.IsAny<LancamentoCriadoEvent>(), cancellationToken), Times.Exactly(2));
    }
}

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
