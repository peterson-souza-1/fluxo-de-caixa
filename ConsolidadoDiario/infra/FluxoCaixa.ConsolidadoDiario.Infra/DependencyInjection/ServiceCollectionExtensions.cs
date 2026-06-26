using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace FluxoCaixa.ConsolidadoDiario.Infra.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddConsolidadoDiarioInfra(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ConsolidadoDiario");
        if (!string.IsNullOrEmpty(connectionString))
        {
            services.AddDbContext<Data.ConsolidadoDiarioDbContext>(options =>
                options.UseSqlServer(connectionString));
        }

        var redisConfiguration = configuration["Redis:Configuration"];
        if (!string.IsNullOrEmpty(redisConfiguration))
        {
            var mux = ConnectionMultiplexer.Connect(redisConfiguration);
            services.AddSingleton<IConnectionMultiplexer>(mux);
        }

        services.AddScoped<Domain.Repository.IConsolidadoDiarioRepository, Data.Repository.ConsolidadoDiarioRepository>();

        return services;
    }
}
