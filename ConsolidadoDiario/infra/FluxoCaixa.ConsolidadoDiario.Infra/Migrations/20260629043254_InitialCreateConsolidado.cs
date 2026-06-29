using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FluxoCaixa.ConsolidadoDiario.Infra.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateConsolidado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SaldoDiario",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Data = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Saldo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CorrelationId = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TimeStamp = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaldoDiario", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SaldoDiario_Data",
                table: "SaldoDiario",
                column: "Data");

            migrationBuilder.CreateIndex(
                name: "IX_SaldoDiario_Data_TimeStamp",
                table: "SaldoDiario",
                columns: new[] { "Data", "TimeStamp" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SaldoDiario_TimeStamp",
                table: "SaldoDiario",
                column: "TimeStamp");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SaldoDiario");
        }
    }
}
