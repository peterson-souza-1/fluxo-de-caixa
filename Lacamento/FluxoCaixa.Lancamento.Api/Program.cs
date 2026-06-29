using FluxoCaixa.Lancamento.Api.Common.Abstractions;
using FluxoCaixa.Lancamento.Api.Common.Behaviors.MessageBus;
using FluxoCaixa.Lancamento.Api.Common.Data;
using FluxoCaixa.Lancamento.Api.Feature.CriarLancamento;
using Scalar.AspNetCore;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLancamentoData(builder.Configuration);
builder.Services.AddScoped<ILancamentoStorage, LancamentoStorage>();
builder.Services.AddScoped<CriarLancamentoHandler>();
builder.Services.AddScoped<CriarLancamentoLockFilter>();

var redisConfiguration = builder.Configuration["Redis:Configuration"];
if (!string.IsNullOrWhiteSpace(redisConfiguration))
{
    builder.Services.AddSingleton<IConnectionMultiplexer>(ConnectionMultiplexer.Connect(redisConfiguration));
}

builder.Services.AddMessageBus(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddOpenApi(config => {

    config.AddDocumentTransformer((doc, ctx, cancellationToken) =>
    {
        doc.Info.Title = "FluxoCaixa.Lancamento API";
        doc.Info.Description = "API pela gestão de lançamentos financeiros no sistema FluxoCaixa.";
        return Task.CompletedTask;
    });
});


// Minimal-API OpenAPI metadata
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference((options) =>
{
    options.Title = "FluxoCaixa.Lancamento API";
    options.WithTheme(ScalarTheme.Laserwave);
    options.WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);

});
app.ExecuteMigrate();
app.UseHttpsRedirection();

app.MapCriarLancamento();

app.Run();
