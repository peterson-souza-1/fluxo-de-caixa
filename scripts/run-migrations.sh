#!/bin/bash

# Script para executar migrations do Fluxo de Caixa
# Uso: ./scripts/run-migrations.sh [lancamento|consolidado|all]

set -e

echo "=========================================="
echo "Fluxo de Caixa - Database Migrations"
echo "=========================================="
echo ""

MIGRATION_TYPE=${1:-all}

# Cores para output
GREEN='\033[0;32m'
BLUE='\033[0;34m'
YELLOW='\033[1;33m'
NC='\033[0m' # No Color

run_migration() {
    local name=$1
    local project=$2
    
    echo -e "${BLUE}▶ Executando migrations para: ${name}${NC}"
    
    if dotnet ef database update --project "$project"; then
        echo -e "${GREEN}✓ ${name} migrations concluídas com sucesso!${NC}"
        echo ""
    else
        echo -e "\033[0;31m✗ Erro ao executar migrations para ${name}\033[0m"
        exit 1
    fi
}

case $MIGRATION_TYPE in
    lancamento)
        run_migration "Lancamento API" "Lacamento/FluxoCaixa.Lancamento.Api/FluxoCaixa.Lancamento.Api.csproj"
        ;;
    consolidado)
        run_migration "ConsolidadoDiario Infra" "ConsolidadoDiario/infra/FluxoCaixa.ConsolidadoDiario.Infra/FluxoCaixa.ConsolidadoDiario.Infra.csproj"
        ;;
    all)
        run_migration "Lancamento API" "Lacamento/FluxoCaixa.Lancamento.Api/FluxoCaixa.Lancamento.Api.csproj"
        run_migration "ConsolidadoDiario Infra" "ConsolidadoDiario/infra/FluxoCaixa.ConsolidadoDiario.Infra/FluxoCaixa.ConsolidadoDiario.Infra.csproj"
        ;;
    *)
        echo -e "${YELLOW}Uso: $0 [lancamento|consolidado|all]${NC}"
        exit 1
        ;;
esac

echo -e "${GREEN}=========================================="
echo "Todas as migrations foram executadas!"
echo "==========================================${NC}"
