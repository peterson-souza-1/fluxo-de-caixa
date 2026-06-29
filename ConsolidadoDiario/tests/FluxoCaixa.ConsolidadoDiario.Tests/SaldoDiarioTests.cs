using FluxoCaixa.ConsolidadoDiario.Domain.Entities;

namespace FluxoCaixa.ConsolidadoDiario.Tests.Domain.Entities;

public class SaldoDiarioTests
{
    [Fact]
    public void CriarComBaseNoLancamento_QuandoNaoHaSaldoAnterior_DeveCriarComSaldoIgualAoLancamento()
    {
        // Arrange
        SaldoDiario? ultimoSaldo = null;
        const decimal valorLancamento = 150.75m;
        var data = DateTime.UtcNow.Date;
        var correlationId = Guid.NewGuid().ToString();

        // Act
        var novoSaldoDiario = SaldoDiario.CriarComBaseNoLancamento(ultimoSaldo, valorLancamento, data, correlationId);

        // Assert
        Assert.NotNull(novoSaldoDiario);
        Assert.Equal(valorLancamento, novoSaldoDiario.Saldo);
        Assert.Equal(data, novoSaldoDiario.Data);
        Assert.Equal(correlationId.ToString(), novoSaldoDiario.CorrelationId);
    }

    [Theory]
    [InlineData(1000, 250.50, 1250.50)]
    [InlineData(1000, -150, 850)]
    [InlineData(500, -500, 0)]
    [InlineData(0, 75.25, 75.25)]
    public void CriarComBaseNoLancamento_QuandoHaSaldoAnterior_DeveCalcularCorretamenteNovoSaldo(
        decimal saldoAnteriorValor, decimal valorLancamento, decimal saldoEsperado)
    {
        // Arrange
        var data = DateTime.UtcNow.Date;
        var correlationId = Guid.NewGuid().ToString();
        
        var ultimoSaldo = SaldoDiario.CriarComBaseNoLancamento(null, saldoAnteriorValor, data, correlationId);
        // Act
        var novoSaldoDiario = SaldoDiario.CriarComBaseNoLancamento(ultimoSaldo, valorLancamento, data, correlationId);

        // Assert
        Assert.NotNull(novoSaldoDiario);
        Assert.Equal(saldoEsperado, novoSaldoDiario.Saldo);
    }
}