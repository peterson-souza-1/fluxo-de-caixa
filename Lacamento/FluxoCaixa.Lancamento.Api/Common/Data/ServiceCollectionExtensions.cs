using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FluxoCaixa.Lancamento.Api.Common.Data;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddLancamentoData(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Lancamento");
        if (!string.IsNullOrEmpty(connectionString))
        {
            services.AddDbContext<LancamentoDbContext>(options =>
                options.UseSqlServer(connectionString));
        }

        return services;
    }
}
