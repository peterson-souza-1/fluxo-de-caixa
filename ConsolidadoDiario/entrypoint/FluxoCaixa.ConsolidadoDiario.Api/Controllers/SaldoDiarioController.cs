using FluxoCaixa.ConsolidadoDiario.Application.UseCases.ConsultarSaldoDiarioUseCase;
using Microsoft.AspNetCore.Mvc;

namespace FluxoCaixa.ConsolidadoDiario.Api.Controllers;

/// <summary>
/// Controller responsável pela consulta de saldos diários consolidados.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[ApiExplorerSettings(GroupName = "v1")]
[Produces("application/json")]
public class SaldoDiarioController : ControllerBase
{
    private readonly ILogger<SaldoDiarioController> _logger;

    public SaldoDiarioController(ILogger<SaldoDiarioController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Endpoint de exemplo para garantir que o controller está funcionando.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Ping()
    {
        return Ok("ConsolidadoDiario.Api is running.");
    }
    [HttpGet("saldo-diario")]
    public async Task<IActionResult> Consultar([FromQuery] ConsultarSaldoRequest consultarSaldoRequest, [FromServices] ConsultarSaldoUseCase consultarSaldoDiarioUseCase)
    {
        var result = await consultarSaldoDiarioUseCase.Execute(consultarSaldoRequest);
        return Ok(result);
    }   
}