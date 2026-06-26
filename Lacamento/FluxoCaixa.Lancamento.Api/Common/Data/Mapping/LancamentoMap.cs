using FluxoCaixa.Lancamento.Api.Common.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FluxoCaixa.Lancamento.Api.Common.Data.Mapping;

public class LancamentoMap : IEntityTypeConfiguration<LancamentoDomain>
{
    public void Configure(EntityTypeBuilder<LancamentoDomain> builder)
    {
        builder.ToTable("Lancamento");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedNever();

        builder.Property(x => x.CorrelationId)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Valor)
            .HasColumnType("decimal(18,2)")
            .IsRequired();

        builder.Property(x => x.Tipo)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Descricao)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(x => x.DataCriacao)
            .IsRequired();
    }
}
