using FluxoCaixa.Lancamento.Api.Common;

namespace FluxoCaixa.Lancamento.Api.Feature.CriarLancamento;

public static class CriarLancamentoEndpoint
{
    public static void MapCriarLancamento(this WebApplication app)
    {
        app.MapPost("/lancamentos", Handle)
            .AddEndpointFilter<CriarLancamentoLockFilter>()
            .WithName("CriarLancamento")
            .WithOpenApi()
            .Produces<CriarLancamentoResponse>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status409Conflict);
    }

    private static async Task<IResult> Handle(
        CriarLancamentoRequest request,
        CriarLancamentoHandler handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.ExecuteAsync(request, cancellationToken);

        if (result.IsSuccess)
            return Results.Created($"/lancamentos/{result.Value.CorrelationId}", result.Value);

        return result.Status switch
        {
            ResultStatus.ValidationError => Results.BadRequest(new { error = result.Error }),
            ResultStatus.Conflict => Results.Conflict(new { error = result.Error }),
            _ => Results.BadRequest(new { error = result.Error })
        };
    }
}
