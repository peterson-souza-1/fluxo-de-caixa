using Moq;
using FluxoCaixa.Lancamento.Api.Common;
using FluxoCaixa.Lancamento.Api.Common.Abstractions;
using FluxoCaixa.Lancamento.Api.Common.Domain;
using FluxoCaixa.Lancamento.Api.Feature.CriarLancamento;
using LancamentoCriado;

namespace FluxoCaixa.Lancamento.Tests.Features.CriarLancamento;

public class CriarLancamentoHandlerTests
{
    private readonly Mock<ILancamentoStorage> _storageMock;
    private readonly Mock<IMessageBus> _messageBusMock;
    private readonly CriarLancamentoHandler _handler;

    public CriarLancamentoHandlerTests()
    {
        _storageMock = new Mock<ILancamentoStorage>();
        _messageBusMock = new Mock<IMessageBus>();
        _handler = new CriarLancamentoHandler(_storageMock.Object, _messageBusMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_WithValidRequest_ShouldReturnSuccess()
    {
        var request = new CriarLancamentoRequest("corr-123", 100, "ENTRADA", "Test", DateTime.UtcNow);
        var cancellationToken = CancellationToken.None;

        _storageMock
            .Setup(x => x.SaveLancamentoAsync(It.IsAny<LancamentoDomain>(), cancellationToken))
            .Returns(Task.CompletedTask);

        _messageBusMock
            .Setup(x => x.PublishAsync(It.IsAny<LancamentoCriadoEvent>(), cancellationToken))
            .Returns(Task.CompletedTask);

        var result = await _handler.ExecuteAsync(request, cancellationToken);

        Assert.NotNull(result);
        Assert.True(result.IsSuccess);
        Assert.Equal("corr-123", result.Value.CorrelationId);

        _storageMock.Verify(x => x.SaveLancamentoAsync(It.IsAny<LancamentoDomain>(), cancellationToken), Times.Once);
        _messageBusMock.Verify(x => x.PublishAsync(It.IsAny<LancamentoCriadoEvent>(), cancellationToken), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WithSaidaTipo_ShouldNegateValor()
    {
        var request = new CriarLancamentoRequest("corr-456", 50, "SAIDA", "Test", DateTime.UtcNow);
        var cancellationToken = CancellationToken.None;

        _storageMock
            .Setup(x => x.SaveLancamentoAsync(It.IsAny<LancamentoDomain>(), cancellationToken))
            .Returns(Task.CompletedTask);

        _messageBusMock
            .Setup(x => x.PublishAsync(It.IsAny<LancamentoCriadoEvent>(), cancellationToken))
            .Returns(Task.CompletedTask);

        var result = await _handler.ExecuteAsync(request, cancellationToken);

        Assert.True(result.IsSuccess);

        _storageMock.Verify(x => x.SaveLancamentoAsync(
            It.Is<LancamentoDomain>(e => e.Valor == -50 && e.Tipo == "SAIDA"),
            cancellationToken), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WithEmptyCorrelationId_ShouldReturnValidationFailure()
    {
        var request = new CriarLancamentoRequest(string.Empty, 100, "ENTRADA", "Test", DateTime.UtcNow);
        var cancellationToken = CancellationToken.None;

        var result = await _handler.ExecuteAsync(request, cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal(ResultStatus.ValidationError, result.Status);
        Assert.Contains("CorrelationId não pode estar em branco", result.Error);
    }

    [Fact]
    public async Task ExecuteAsync_WithNullCorrelationId_ShouldReturnValidationFailure()
    {
        var request = new CriarLancamentoRequest(null!, 100, "ENTRADA", "Test", DateTime.UtcNow);
        var cancellationToken = CancellationToken.None;

        var result = await _handler.ExecuteAsync(request, cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal(ResultStatus.ValidationError, result.Status);
        Assert.Contains("CorrelationId não pode estar em branco", result.Error);
    }

    [Fact]
    public async Task ExecuteAsync_WithNegativeValor_ShouldReturnValidationFailure()
    {
        var request = new CriarLancamentoRequest("corr-789", -100, "ENTRADA", "Test", DateTime.UtcNow);
        var cancellationToken = CancellationToken.None;

        var result = await _handler.ExecuteAsync(request, cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal(ResultStatus.ValidationError, result.Status);
        Assert.Contains("Valor deve ser maior que zero", result.Error);
    }

    [Fact]
    public async Task ExecuteAsync_WithZeroValor_ShouldReturnValidationFailure()
    {
        var request = new CriarLancamentoRequest("corr-000", 0, "ENTRADA", "Test", DateTime.UtcNow);
        var cancellationToken = CancellationToken.None;

        var result = await _handler.ExecuteAsync(request, cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal(ResultStatus.ValidationError, result.Status);
        Assert.Contains("Valor deve ser maior que zero", result.Error);
    }

    [Fact]
    public async Task ExecuteAsync_WithEmptyTipo_ShouldReturnValidationFailure()
    {
        var request = new CriarLancamentoRequest("corr-111", 100, string.Empty, "Test", DateTime.UtcNow);
        var cancellationToken = CancellationToken.None;

        var result = await _handler.ExecuteAsync(request, cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal(ResultStatus.ValidationError, result.Status);
        Assert.Contains("Tipo deve ser 'entrada' ou 'saida", result.Error);
    }

    [Fact]
    public async Task ExecuteAsync_WithNullTipo_ShouldReturnValidationFailure()
    {
        var request = new CriarLancamentoRequest("corr-111", 100, null!, "Test", DateTime.UtcNow);
        var cancellationToken = CancellationToken.None;

        var result = await _handler.ExecuteAsync(request, cancellationToken);

        Assert.False(result.IsSuccess);
        Assert.Equal(ResultStatus.ValidationError, result.Status);
        Assert.Contains("Tipo deve ser 'entrada' ou 'saida", result.Error);
    }

    [Fact]
    public async Task ExecuteAsync_EventPublishedWithCorrectData()
    {
        var request = new CriarLancamentoRequest("corr-666", 75, "ENTRADA", "Test Desc", DateTime.UtcNow);
        var cancellationToken = CancellationToken.None;

        _storageMock
            .Setup(x => x.SaveLancamentoAsync(It.IsAny<LancamentoDomain>(), cancellationToken))
            .Returns(Task.CompletedTask);

        _messageBusMock
            .Setup(x => x.PublishAsync(It.IsAny<LancamentoCriadoEvent>(), cancellationToken))
            .Returns(Task.CompletedTask);

        await _handler.ExecuteAsync(request, cancellationToken);

        _messageBusMock.Verify(
            x => x.PublishAsync(
                It.Is<LancamentoCriadoEvent>(e =>
                    e.CorrelationId == "corr-666" &&
                    e.Valor == 75 &&
                    e.Tipo == "ENTRADA" &&
                    e.Descricao == "Test Desc"),
                cancellationToken),
            Times.Once);
    }

    [Theory]
    [InlineData("entrada")]
    [InlineData("ENTRADA")]
    [InlineData("Entrada")]
    public async Task ExecuteAsync_WithDifferentTipoCase_ShouldPreserveValor(string tipo)
    {
        var request = new CriarLancamentoRequest("corr-case", 100, tipo, "Test", DateTime.UtcNow);
        var cancellationToken = CancellationToken.None;

        _storageMock
            .Setup(x => x.SaveLancamentoAsync(It.IsAny<LancamentoDomain>(), cancellationToken))
            .Returns(Task.CompletedTask);

        _messageBusMock
            .Setup(x => x.PublishAsync(It.IsAny<LancamentoCriadoEvent>(), cancellationToken))
            .Returns(Task.CompletedTask);

        var result = await _handler.ExecuteAsync(request, cancellationToken);

        Assert.True(result.IsSuccess);
        
        _storageMock.Verify(x => x.SaveLancamentoAsync(
            It.Is<LancamentoDomain>(e => e.Valor == 100 && e.Tipo.Equals("entrada", StringComparison.OrdinalIgnoreCase)),
            cancellationToken), Times.Once);
    }

    [Theory]
    [InlineData("saida")]
    [InlineData("SAIDA")]
    [InlineData("Saida")]
    public async Task ExecuteAsync_WithDifferentSaidaCase_ShouldNegateValor(string tipo)
    {
        var request = new CriarLancamentoRequest("corr-saida-case", 100, tipo, "Test", DateTime.UtcNow);
        var cancellationToken = CancellationToken.None;

        _storageMock
            .Setup(x => x.SaveLancamentoAsync(It.IsAny<LancamentoDomain>(), cancellationToken))
            .Returns(Task.CompletedTask);

        _messageBusMock
            .Setup(x => x.PublishAsync(It.IsAny<LancamentoCriadoEvent>(), cancellationToken))
            .Returns(Task.CompletedTask);

        var result = await _handler.ExecuteAsync(request, cancellationToken);

        Assert.True(result.IsSuccess);

        _storageMock.Verify(x => x.SaveLancamentoAsync(
            It.Is<LancamentoDomain>(e => e.Valor == -100 && e.Tipo.Equals("saida", StringComparison.OrdinalIgnoreCase)),
            cancellationToken), Times.Once);
    }
}
