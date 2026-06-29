using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using FluxoCaixa.ConsolidadoDiario.Domain.Entities;

namespace FluxoCaixa.ConsolidadoDiario.Infra.Data.Mapping;

public class SaldoDiarioMap : IEntityTypeConfiguration<SaldoDiario>
{
    public void Configure(EntityTypeBuilder<SaldoDiario> builder)
    {
        builder.ToTable("SaldoDiario");

        // Shadow primary key Id (append-only records
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Data).IsRequired();
        builder.HasIndex(x => x.Data);

        builder.Property(x => x.Saldo).HasColumnType("decimal(18,2)").IsRequired();
        builder.Property(x => x.CorrelationId).HasMaxLength(200).IsRequired();
        builder.Property(x => x.DataCriacao).IsRequired();
        builder.Property(x => x.TimeStamp).IsRequired();
        builder.HasIndex(x => x.TimeStamp);
        builder.HasIndex( (x) => new { x.Data, x.TimeStamp }).IsUnique();
        builder.HasIndex(x => x.CorrelationId).IsUnique();
    }
}
