using FluxoCaixa.Lancamento.Api.Feature.CriarLancamento;

namespace FluxoCaixa.Lancamento.Tests.Features.CriarLancamento;

public class CriarLancamentoModelsTests
{
    [Fact]
    public void CriarLancamentoRequest_ShouldCreateInstance()
    {
        var request = new CriarLancamentoRequest(
            "corr-123",
            100,
            "ENTRADA",
            "Test");

        Assert.Equal("corr-123", request.CorrelationId);
        Assert.Equal(100, request.Valor);
        Assert.Equal("ENTRADA", request.Tipo);
        Assert.Equal("Test", request.Descricao);
    }

    [Fact]
    public void CriarLancamentoResponse_ShouldCreateInstance()
    {
        var id = Guid.NewGuid();
        var response = new CriarLancamentoResponse(
            id,
            "corr-456",
            -50,
            "SAIDA");

        Assert.Equal(id, response.Id);
        Assert.Equal("corr-456", response.CorrelationId);
        Assert.Equal(-50, response.Valor);
        Assert.Equal("SAIDA", response.Tipo);
    }

    [Fact]
    public void LancamentoCriadoEvent_ShouldCreateInstance()
    {
        var id = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var @event = new LancamentoCriadoEvent(
            id,
            "corr-789",
            75,
            "ENTRADA",
            "Test Event",
            now);

        Assert.Equal(id, @event.Id);
        Assert.Equal("corr-789", @event.CorrelationId);
        Assert.Equal(75, @event.Valor);
        Assert.Equal("ENTRADA", @event.Tipo);
        Assert.Equal("Test Event", @event.Descricao);
        Assert.Equal(now, @event.DataCriacao);
    }

    [Fact]
    public void CriarLancamentoRequest_RecordEquality()
    {
        var request1 = new CriarLancamentoRequest("corr-123", 100, "ENTRADA", "Test");
        var request2 = new CriarLancamentoRequest("corr-123", 100, "ENTRADA", "Test");
        var request3 = new CriarLancamentoRequest("corr-456", 100, "ENTRADA", "Test");

        Assert.Equal(request1, request2);
        Assert.NotEqual(request1, request3);
    }

    [Fact]
    public void CriarLancamentoResponse_RecordEquality()
    {
        var id1 = Guid.NewGuid();
        var response1 = new CriarLancamentoResponse(id1, "corr-123", 100, "ENTRADA");
        var response2 = new CriarLancamentoResponse(id1, "corr-123", 100, "ENTRADA");
        var response3 = new CriarLancamentoResponse(id1, "corr-123", 50, "ENTRADA");

        Assert.Equal(response1, response2);
        Assert.NotEqual(response1, response3);
    }

    [Fact]
    public void LancamentoCriadoEvent_RecordEquality()
    {
        var id = Guid.NewGuid();
        var now = DateTime.UtcNow;
        var event1 = new LancamentoCriadoEvent(id, "corr-123", 100, "ENTRADA", "Test", now);
        var event2 = new LancamentoCriadoEvent(id, "corr-123", 100, "ENTRADA", "Test", now);
        var event3 = new LancamentoCriadoEvent(Guid.NewGuid(), "corr-123", 100, "ENTRADA", "Test", now);

        Assert.Equal(event1, event2);
        Assert.NotEqual(event1, event3);
    }

    [Fact]
    public void CriarLancamentoRequest_ToString()
    {
        var request = new CriarLancamentoRequest("corr-123", 100, "ENTRADA", "Test");
        var str = request.ToString();

        Assert.Contains("corr-123", str);
        Assert.Contains("100", str);
        Assert.Contains("ENTRADA", str);
    }
}
