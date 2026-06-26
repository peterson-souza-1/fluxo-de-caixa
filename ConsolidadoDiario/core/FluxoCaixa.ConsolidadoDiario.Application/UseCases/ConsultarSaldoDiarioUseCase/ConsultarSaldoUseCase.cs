using FluxoCaixa.ConsolidadoDiario.Domain.Repository;

namespace FluxoCaixa.ConsolidadoDiario.Application.UseCases.ConsultarSaldoDiarioUseCase
{
    public class ConsultarSaldoUseCase
    {
        private readonly IConsolidadoDiarioRepository _saldoDiarioRepository;

        public ConsultarSaldoUseCase(IConsolidadoDiarioRepository saldoDiarioRepository)
        {
            _saldoDiarioRepository = saldoDiarioRepository;
        }

        public async Task<IEnumerable<ConsultarSaldoResponse>> Execute(ConsultarSaldoRequest request)
        {
            ValidarFiltroData(request.DataInicio, request.DataFim);

            var saldos = await _saldoDiarioRepository.ConsultarPorPeriodo(request.DataInicio, request.DataFim);

            return saldos.Select(saldo => (ConsultarSaldoResponse)saldo).ToList();
        }

        private void ValidarFiltroData(DateTime dataInicio, DateTime dataFim)
        {
            if (dataInicio > dataFim)
            {
                throw new ArgumentException("A data de início não pode ser maior que a data de fim.");
            }
        }
    }
}
