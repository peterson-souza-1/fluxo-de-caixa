using FluxoCaixa.ConsolidadoDiario.Application.UseCases.SalvarSaldoDiario;
using FluxoCaixa.ConsolidadoDiario.Domain.Entities;
using FluxoCaixa.ConsolidadoDiario.Domain.Repository;
using Moq;

namespace FluxoCaixa.ConsolidadoDiario.Tests.Application.UseCases.SalvarSaldoDiario;
public class SalvarSaldoDiarioUseCaseTests
{
    private readonly Mock<IConsolidadoDiarioRepository> _repositoryMock;
    private readonly SalvarSaldoDiarioUseCase _useCase;

    public SalvarSaldoDiarioUseCaseTests()
    {
        _repositoryMock = new Mock<IConsolidadoDiarioRepository>();
        _useCase = new SalvarSaldoDiarioUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_DeveChamarRepositorioParaObterUltimoSaldoESalvarNovoSaldo()
    {
        // Arrange
        var request = new SalvarSaldoDiarioRequest(
            Data: DateTime.UtcNow.Date,
            Saldo: 100.50m,
            CorrelationId: Guid.NewGuid().ToString()
        );

        // Configura o mock para retornar null, simulando o primeiro lançamento do dia
        _repositoryMock
            .Setup(r => r.GetSaldoDiarioAsync(It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((SaldoDiario?)null);

        // Configura o mock para o método de salvar, sem se preocupar com o que ele faz
        _repositoryMock
            .Setup(r => r.SaveSaldoDiarioAsync(It.IsAny<SaldoDiario>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.ExecuteAsync(request, CancellationToken.None);

        // Assert
        // Verifica se o método para obter o último saldo foi chamado exatamente uma vez.
        _repositoryMock.Verify(r => r.GetSaldoDiarioAsync(request.Data, It.IsAny<CancellationToken>()), Times.Once);

        // Verifica se o método para salvar foi chamado exatamente uma vez com um objeto SaldoDiario
        // cujo saldo é igual ao do request (pois não havia saldo anterior).
        _repositoryMock.Verify(r => r.SaveSaldoDiarioAsync(
            It.Is<SaldoDiario>(s => s.Saldo == request.Saldo), 
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_ComSaldoAnterior_DeveCalcularNovoSaldoCorretamente()
    {
        // Arrange
        var data = DateTime.UtcNow.Date;
        var correlationId = Guid.NewGuid().ToString();
        var saldoAnterior = 500m;
        var novoValor = 250m;

        var ultimoSaldo = SaldoDiario.CriarComBaseNoLancamento(null, saldoAnterior, data, correlationId);
        var request = new SalvarSaldoDiarioRequest(
            Data: data,
            Saldo: novoValor,
            CorrelationId: Guid.NewGuid().ToString()
        );

        _repositoryMock
            .Setup(r => r.GetSaldoDiarioAsync(data, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ultimoSaldo);

        _repositoryMock
            .Setup(r => r.SaveSaldoDiarioAsync(It.IsAny<SaldoDiario>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.ExecuteAsync(request, CancellationToken.None);

        // Assert
        var saldoEsperado = saldoAnterior + novoValor;
        _repositoryMock.Verify(r => r.SaveSaldoDiarioAsync(
            It.Is<SaldoDiario>(s => s.Saldo == saldoEsperado),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_DeveUsarADataDoRequest()
    {
        // Arrange
        var data = new DateTime(2026, 6, 15);
        var request = new SalvarSaldoDiarioRequest(
            Data: data,
            Saldo: 100m,
            CorrelationId: Guid.NewGuid().ToString()
        );

        _repositoryMock
            .Setup(r => r.GetSaldoDiarioAsync(It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((SaldoDiario?)null);

        _repositoryMock
            .Setup(r => r.SaveSaldoDiarioAsync(It.IsAny<SaldoDiario>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.ExecuteAsync(request, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(r => r.GetSaldoDiarioAsync(data, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_DeveSalvarComCorrelationIdDoRequest()
    {
        // Arrange
        var correlationId = Guid.NewGuid().ToString();
        var request = new SalvarSaldoDiarioRequest(
            Data: DateTime.UtcNow.Date,
            Saldo: 100m,
            CorrelationId: correlationId
        );

        _repositoryMock
            .Setup(r => r.GetSaldoDiarioAsync(It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((SaldoDiario?)null);

        _repositoryMock
            .Setup(r => r.SaveSaldoDiarioAsync(It.IsAny<SaldoDiario>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.ExecuteAsync(request, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(r => r.SaveSaldoDiarioAsync(
            It.Is<SaldoDiario>(s => s.CorrelationId == correlationId),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(100, 50, 150)]
    [InlineData(1000, -250, 750)]
    [InlineData(0, 500, 500)]
    [InlineData(999.99, 0.01, 1000)]
    public async Task ExecuteAsync_ComVariosValores_DeveCalcularCorretamente(
        decimal saldoAnterior, decimal novoValor, decimal saldoEsperado)
    {
        // Arrange
        var data = DateTime.UtcNow.Date;
        var correlationId = Guid.NewGuid().ToString();

        var ultimoSaldo = SaldoDiario.CriarComBaseNoLancamento(null, saldoAnterior, data, correlationId);
        var request = new SalvarSaldoDiarioRequest(
            Data: data,
            Saldo: novoValor,
            CorrelationId: Guid.NewGuid().ToString()
        );

        _repositoryMock
            .Setup(r => r.GetSaldoDiarioAsync(data, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ultimoSaldo);

        _repositoryMock
            .Setup(r => r.SaveSaldoDiarioAsync(It.IsAny<SaldoDiario>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.ExecuteAsync(request, CancellationToken.None);

        // Assert
        _repositoryMock.Verify(r => r.SaveSaldoDiarioAsync(
            It.Is<SaldoDiario>(s => s.Saldo == saldoEsperado),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_ComCancellationToken_DeveRepassarParoRepository()
    {
        // Arrange
        var cancellationToken = new CancellationToken();
        var request = new SalvarSaldoDiarioRequest(
            Data: DateTime.UtcNow.Date,
            Saldo: 100m,
            CorrelationId: Guid.NewGuid().ToString()
        );

        _repositoryMock
            .Setup(r => r.GetSaldoDiarioAsync(It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((SaldoDiario?)null);

        _repositoryMock
            .Setup(r => r.SaveSaldoDiarioAsync(It.IsAny<SaldoDiario>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _useCase.ExecuteAsync(request, cancellationToken);

        // Assert
        _repositoryMock.Verify(
            r => r.SaveSaldoDiarioAsync(It.IsAny<SaldoDiario>(), cancellationToken),
            Times.Once);
    }
}
