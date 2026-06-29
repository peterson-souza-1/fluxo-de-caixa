using FluxoCaixa.Lancamento.Api.Common.Domain;

namespace FluxoCaixa.Lancamento.Tests.Common.Abstractions;

public class LancamentoDomainTests
{
    [Fact]
    public void LancamentoDomain_ShouldCreateInstance()
    {
        var entity = LancamentoDomain.Criar("corr-123", 100, "ENTRADA", "Test", DateTime.UtcNow);

        Assert.NotEqual(Guid.Empty, entity.Id);
        Assert.Equal("corr-123", entity.CorrelationId);
        Assert.Equal(100, entity.Valor);
        Assert.Equal("ENTRADA", entity.Tipo);
        Assert.Equal("Test", entity.Descricao);
    }

    [Fact]
    public void LancamentoDomain_WithSaida_ShouldNormalizeToNegativeValor()
    {
        var entity = LancamentoDomain.Criar("corr-456", 50, "SAIDA", "Test", DateTime.UtcNow);

        Assert.Equal(-50, entity.Valor);
    }

    [Fact]
    public void LancamentoDomain_WithEntrada_ShouldKeepPositiveValor()
    {
        var entity = LancamentoDomain.Criar("corr-789", 75, "ENTRADA", "Test", DateTime.UtcNow);

        Assert.Equal(75, entity.Valor);
    }
}
