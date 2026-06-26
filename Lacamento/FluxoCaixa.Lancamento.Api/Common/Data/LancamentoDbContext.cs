using FluxoCaixa.Lancamento.Api.Common.Domain;
using Microsoft.EntityFrameworkCore;

namespace FluxoCaixa.Lancamento.Api.Common.Data;

public class LancamentoDbContext : DbContext
{
    public LancamentoDbContext(DbContextOptions<LancamentoDbContext> options) : base(options)
    {
    }

    public DbSet<LancamentoDomain> Lancamentos { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new Mapping.LancamentoMap());
        base.OnModelCreating(modelBuilder);
    }
}
