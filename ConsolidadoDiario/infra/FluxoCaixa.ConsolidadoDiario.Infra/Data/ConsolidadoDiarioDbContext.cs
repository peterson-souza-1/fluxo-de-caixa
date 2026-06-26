using Microsoft.EntityFrameworkCore;
using FluxoCaixa.ConsolidadoDiario.Domain.Entities;

namespace FluxoCaixa.ConsolidadoDiario.Infra.Data;

public class ConsolidadoDiarioDbContext : DbContext
{
    public ConsolidadoDiarioDbContext(DbContextOptions<ConsolidadoDiarioDbContext> options) : base(options)
    {
    }

    public DbSet<SaldoDiario> SaldosDiarios { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new Mapping.SaldoDiarioMap());
        base.OnModelCreating(modelBuilder);
    }
}
