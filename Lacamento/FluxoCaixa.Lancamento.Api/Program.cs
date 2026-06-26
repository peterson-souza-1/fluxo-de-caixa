using FluxoCaixa.Lancamento.Api.Common.Abstractions;
using FluxoCaixa.Lancamento.Api.Common.Data;
using FluxoCaixa.Lancamento.Api.Common.Infrastructure;
using FluxoCaixa.Lancamento.Api.Feature.CriarLancamento;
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

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.MapCriarLancamento();

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
