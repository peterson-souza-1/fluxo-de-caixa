using FluxoCaixa.ConsolidadoDiario.Application.UseCases.ConsultarSaldoDiarioUseCase;
using FluxoCaixa.ConsolidadoDiario.Domain.Entities;
using FluxoCaixa.ConsolidadoDiario.Domain.Repository;
using Moq;

namespace FluxoCaixa.ConsolidadoDiario.Tests.Application.UseCases.ConsultarSaldo;

public class ConsultarSaldoUseCaseTests
{
    private readonly Mock<IConsolidadoDiarioRepository> _repositoryMock;
    private readonly ConsultarSaldoUseCase _useCase;

    public ConsultarSaldoUseCaseTests()
    {
        _repositoryMock = new Mock<IConsolidadoDiarioRepository>();
        _useCase = new ConsultarSaldoUseCase(_repositoryMock.Object);
    }

    [Fact]
    public async Task Execute_ComDatasValidas_DeveRetornarSaldosDoPeriodo()
    {
        // Arrange
        var dataInicio = new DateTime(2026, 6, 1);
        var dataFim = new DateTime(2026, 6, 30);
        var request = new ConsultarSaldoRequest { DataInicio = dataInicio, DataFim = dataFim };

        var saldos = new List<SaldoDiario>
        {
            SaldoDiario.CriarComBaseNoLancamento(null, 100m, new DateTime(2026, 6, 1), Guid.NewGuid().ToString()),
            SaldoDiario.CriarComBaseNoLancamento(null, 50m, new DateTime(2026, 6, 2), Guid.NewGuid().ToString())
        };

        _repositoryMock
            .Setup(r => r.ConsultarPorPeriodo(dataInicio, dataFim))
            .ReturnsAsync(saldos);

        // Act
        var resultado = await _useCase.Execute(request);

        // Assert
        Assert.NotNull(resultado);
        Assert.Equal(2, resultado.Count());
        _repositoryMock.Verify(r => r.ConsultarPorPeriodo(dataInicio, dataFim), Times.Once);
    }

    [Fact]
    public async Task Execute_ComDatasValidas_DeveConverterSaldoDiarioParaResponse()
    {
        // Arrange
        var dataInicio = new DateTime(2026, 6, 1);
        var dataFim = new DateTime(2026, 6, 30);
        var request = new ConsultarSaldoRequest { DataInicio = dataInicio, DataFim = dataFim };

        var saldoDiario = SaldoDiario.CriarComBaseNoLancamento(null, 250.75m, dataInicio, Guid.NewGuid().ToString());
        var saldos = new List<SaldoDiario> { saldoDiario };

        _repositoryMock
            .Setup(r => r.ConsultarPorPeriodo(dataInicio, dataFim))
            .ReturnsAsync(saldos);

        // Act
        var resultado = await _useCase.Execute(request);
        var response = resultado.FirstOrDefault();

        // Assert
        Assert.NotNull(response);
        Assert.Equal(dataInicio, response.Data);
        Assert.Equal(250.75m, response.Saldo);
    }

    [Fact]
    public async Task Execute_QuandoNaoHaSaldosDoPeriodo_DeveRetornarListaVazia()
    {
        // Arrange
        var dataInicio = new DateTime(2026, 7, 1);
        var dataFim = new DateTime(2026, 7, 31);
        var request = new ConsultarSaldoRequest { DataInicio = dataInicio, DataFim = dataFim };

        _repositoryMock
            .Setup(r => r.ConsultarPorPeriodo(dataInicio, dataFim))
            .ReturnsAsync(new List<SaldoDiario>());

        // Act
        var resultado = await _useCase.Execute(request);

        // Assert
        Assert.NotNull(resultado);
        Assert.Empty(resultado);
    }

    [Fact]
    public async Task Execute_QuandoDataInicioMaiorQueDataFim_DeveLancarArgumentException()
    {
        // Arrange
        var dataInicio = new DateTime(2026, 6, 30);
        var dataFim = new DateTime(2026, 6, 1);
        var request = new ConsultarSaldoRequest { DataInicio = dataInicio, DataFim = dataFim };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(async () => await _useCase.Execute(request));
    }

    [Fact]
    public async Task Execute_QuandoDataInicioMaiorQueDataFim_DeveConterMensagemEsperada()
    {
        // Arrange
        var dataInicio = new DateTime(2026, 6, 30);
        var dataFim = new DateTime(2026, 6, 1);
        var request = new ConsultarSaldoRequest { DataInicio = dataInicio, DataFim = dataFim };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(async () => await _useCase.Execute(request));
        Assert.Equal("A data de início não pode ser maior que a data de fim.", exception.Message);
    }

    [Fact]
    public async Task Execute_ComMesmaDatas_DeveRetornarSaldoDaqueledia()
    {
        // Arrange
        var data = new DateTime(2026, 6, 15);
        var request = new ConsultarSaldoRequest { DataInicio = data, DataFim = data };

        var saldoDiario = SaldoDiario.CriarComBaseNoLancamento(null, 100m, data, Guid.NewGuid().ToString());
        var saldos = new List<SaldoDiario> { saldoDiario };

        _repositoryMock
            .Setup(r => r.ConsultarPorPeriodo(data, data))
            .ReturnsAsync(saldos);

        // Act
        var resultado = await _useCase.Execute(request);

        // Assert
        Assert.Single(resultado);
    }

    [Fact]
    public async Task Execute_DeveConvertirTodosSaldosDoPeriodo()
    {
        // Arrange
        var dataInicio = new DateTime(2026, 6, 1);
        var dataFim = new DateTime(2026, 6, 3);
        var request = new ConsultarSaldoRequest { DataInicio = dataInicio, DataFim = dataFim };

        var saldos = new List<SaldoDiario>
        {
            SaldoDiario.CriarComBaseNoLancamento(null, 100m, new DateTime(2026, 6, 1), Guid.NewGuid().ToString()),
            SaldoDiario.CriarComBaseNoLancamento(null, 200m, new DateTime(2026, 6, 2), Guid.NewGuid().ToString()),
            SaldoDiario.CriarComBaseNoLancamento(null, 150m, new DateTime(2026, 6, 3), Guid.NewGuid().ToString())
        };

        _repositoryMock
            .Setup(r => r.ConsultarPorPeriodo(dataInicio, dataFim))
            .ReturnsAsync(saldos);

        // Act
        var resultado = await _useCase.Execute(request);

        // Assert
        Assert.Equal(3, resultado.Count());
        var respostas = resultado.ToList();
        Assert.Equal(100m, respostas[0].Saldo);
        Assert.Equal(200m, respostas[1].Saldo);
        Assert.Equal(150m, respostas[2].Saldo);
    }
}
