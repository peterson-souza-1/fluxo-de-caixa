using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FluxoCaixa.ConsolidadoDiario.Infra.Migrations
{
    /// <inheritdoc />
    public partial class AddConstraintUniqueInCorrelationId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_SaldoDiario_CorrelationId",
                table: "SaldoDiario",
                column: "CorrelationId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SaldoDiario_CorrelationId",
                table: "SaldoDiario");
        }
    }
}
