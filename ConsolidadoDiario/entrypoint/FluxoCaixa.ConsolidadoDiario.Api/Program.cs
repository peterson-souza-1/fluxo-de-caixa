using Scalar.AspNetCore;
using FluxoCaixa.ConsolidadoDiario.Infra.DependencyInjection;
using FluxoCaixa.ConsolidadoDiario.Application.UseCases.ConsultarSaldoDiarioUseCase;

var builder = WebApplication.CreateBuilder(args);

// builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddConsolidadoDiarioInfra(builder.Configuration);
builder.Services.AddScoped<ConsultarSaldoUseCase>();
var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference((options) =>
{
    options.Title = "FluxoCaixa.ConsolidadoDiario API";
    options.WithTheme(ScalarTheme.Laserwave);
    options.WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);

});
app.UseHttpsRedirection();

app.MapControllers();

app.Run();
