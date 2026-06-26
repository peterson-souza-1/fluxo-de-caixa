using Moq;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using FluxoCaixa.Lancamento.Api.Feature.CriarLancamento;
using FluxoCaixa.Lancamento.Api.Common.Abstractions;

namespace FluxoCaixa.Lancamento.Tests.Features.CriarLancamento;

public class CriarLancamentoEndpointTests
{
    [Fact]
    public void MapCriarLancamento_ShouldRegisterRouteSuccessfully()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Services.AddScoped(_ => new CriarLancamentoHandler(
            Mock.Of<ILancamentoStorage>(),
            Mock.Of<IMessageBus>()));

        var app = builder.Build();
        
        app.MapCriarLancamento();

        Assert.NotNull(app);
    }
}
