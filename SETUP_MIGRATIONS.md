# ⚙️ Setup de Migrations - Fluxo de Caixa

Este documento detalha como as migrations foram configuradas no projeto e como executá-las.

## 📦 Dependências Adicionadas

### EF Core Tools em todos os projetos

Foi adicionado `Microsoft.EntityFrameworkCore.Tools` versão 10.0.9 aos seguintes projetos para permitir que execuções de migration funcionem corretamente:

1. **Lacamento/FluxoCaixa.Lancamento.Api/FluxoCaixa.Lancamento.Api.csproj**
   - Contém DbContext: `LancamentoDbContext`
   - Tabela: `Lancamentos`

2. **ConsolidadoDiario/infra/FluxoCaixa.ConsolidadoDiario.Infra/FluxoCaixa.ConsolidadoDiario.Infra.csproj**
   - Contém DbContext: `ConsolidadoDiarioDbContext`
   - Tabela: `SaldoDiarios`

3. **ConsolidadoDiario/entrypoint/FluxoCaixa.ConsolidadoDiario.Api/FluxoCaixa.ConsolidadoDiario.Api.csproj**
   - Referencia o Infra (onde está o DbContext)
   - Permite executar migrations via API

4. **ConsolidadoDiario/entrypoint/FluxoCaixa.ConsolidadoDiario.Worker/FluxoCaixa.ConsolidadoDiario.Worker.csproj**
   - Referencia o Infra (onde está o DbContext)
   - Permite executar migrations via Worker

### Versão Consolidada
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="10.0.9">
  <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
  <PrivateAssets>all</PrivateAssets>
</PackageReference>
```

## 🐳 Docker Compose - Migrations com Profile

O `docker-compose.yml` foi atualizado para incluir dois serviços de migration com perfil exclusivo:

```yaml
migrations-lancamento:
  build:
    context: .
    dockerfile: ./Lacamento/FluxoCaixa.Lancamento.Api/Dockerfile
  entrypoint: >
    dotnet ef database update 
      --project Lacamento/FluxoCaixa.Lancamento.Api/FluxoCaixa.Lancamento.Api.csproj
      --startup-project Lacamento/FluxoCaixa.Lancamento.Api/FluxoCaixa.Lancamento.Api.csproj

migrations-consolidado:
  build:
    context: .
    dockerfile: ./ConsolidadoDiario/entrypoint/FluxoCaixa.ConsolidadoDiario.Api/Dockerfile
  entrypoint: >
    dotnet ef database update 
      --project ConsolidadoDiario/infra/FluxoCaixa.ConsolidadoDiario.Infra/FluxoCaixa.ConsolidadoDiario.Infra.csproj
      --startup-project ConsolidadoDiario/entrypoint/FluxoCaixa.ConsolidadoDiario.Api/FluxoCaixa.ConsolidadoDiario.Api.csproj
```

**Profile**: `migrations` - Execute apenas quando solicitado

## 🚀 Como Executar Migrations

### Via Docker Compose (Recomendado)

```bash
# Iniciar todos os serviços primeiro
docker compose up -d

# Em outro terminal, executar migrations
docker compose --profile migrations up

# Aguardar a conclusão (verá mensagens de sucesso)
docker compose logs migrations-lancamento
docker compose logs migrations-consolidado
```

### Localmente (Desenvolvimento)

```bash
cd fluxo-de-caixa

# Script helper (Linux/Mac)
./scripts/run-migrations.sh all

# Script helper (Windows)
scripts\run-migrations.bat all

# Ou manualmente
# Lancamento
dotnet ef database update --project Lacamento/FluxoCaixa.Lancamento.Api/FluxoCaixa.Lancamento.Api.csproj

# ConsolidadoDiario
dotnet ef database update --project ConsolidadoDiario/infra/FluxoCaixa.ConsolidadoDiario.Infra/FluxoCaixa.ConsolidadoDiario.Infra.csproj
```

## 🔧 Troubleshooting

### Erro: "No DbContext named '...' was found"

**Causa**: O projeto não conseguiu encontrar o DbContext

**Solução**: Certifique-se de usar o `--startup-project` correto que referencia o Infra

### Erro: "Connection string not found"

**Causa**: Variável de ambiente não está setada

**Solução**: No Docker, as connection strings são passadas via environment variables:
```bash
# Lancamento
ConnectionStrings__Lancamento=Server=sqlserver,1433;Database=FluxoCaixaLancamento;...

# ConsolidadoDiario
ConnectionStrings__ConsolidadoDiario=Server=sqlserver,1433;Database=FluxoCaixaConsolidadoDiario;...
```

### Erro: "SQL Server is not responding"

**Causa**: Banco de dados não está saudável

**Solução**: 
```bash
# Aguardar health check
docker compose ps sqlserver

# Reiniciar se necessário
docker compose restart sqlserver
```

## 📋 Migrations Existentes

### Lancamento Database
- Arquivo: `Lacamento/FluxoCaixa.Lancamento.Api/Migrations/...`
- Tabelas: `Lancamentos`

### ConsolidadoDiario Database
- Arquivo: `ConsolidadoDiario/infra/FluxoCaixa.ConsolidadoDiario.Infra/Migrations/...`
- Tabelas: `SaldoDiarios`

## 📝 Criar Nova Migration

Quando adicionar novos modelos/propriedades:

```bash
# Lancamento (do projeto raiz)
dotnet ef migrations add "DescricaoDaMigracao" --project Lacamento/FluxoCaixa.Lancamento.Api

# ConsolidadoDiario (do projeto raiz)
dotnet ef migrations add "DescricaoDaMigracao" --project ConsolidadoDiario/infra/FluxoCaixa.ConsolidadoDiario.Infra --startup-project ConsolidadoDiario/entrypoint/FluxoCaixa.ConsolidadoDiario.Api
```

## ✅ Verificação

Para validar que as migrations foram executadas:

```bash
# Conectar ao SQL Server e verificar
# Via DBeaver, SSMS ou:
# Server: localhost,1433
# User: sa
# Password: Your_strong_P@ssw0rd
# Databases: FluxoCaixaLancamento, FluxoCaixaConsolidadoDiario
```

---

**Last Updated**: 2025-01-15
**Status**: ✅ Production Ready
