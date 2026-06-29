# Fluxo de Caixa - Sistema de Controle de Lançamentos e Consolidação Diária

## 📋 Descrição do Projeto

Sistema distribuído de controle de fluxo de caixa desenvolvido em **.NET 10** com arquitetura de **Vertical Slice** e **Clean Architecture**. O sistema é responsável por:

- **Registrar Lançamentos**: API que recebe transações financeiras (entradas/saídas)
- **Consolidar Saldo Diário**: Worker que processa eventos de lançamentos e mantém o saldo consolidado
- **Consultar Saldo**: API que fornece informações de saldo para períodos específicos

A comunicação entre os componentes ocorre via **RabbitMQ** (event-driven), com persistência em **SQL Server** e cache em **Redis**.

## 🏗️ Arquitetura

### Componentes Principais

```
┌─────────────────────────────────────────────────────────────┐
│                    Fluxo de Caixa System                    │
├─────────────────────────────────────────────────────────────┤
│  Lancamento.Api (5000)  →  RabbitMQ  →  ConsolidadoDiario   │
│  - Registra transações     Event-Driven    - Consolida saldo │
│  - Publica eventos        (MassTransit)    - Consulta saldo  │
│  - Database: Lancamentos   Message Broker   - Database: Saldo│
└─────────────────────────────────────────────────────────────┘
  ↓ Persistência ↓ Cache ↓ Locks
┌──────────────────────────────────────────────────────────────┐
│ SQL Server 2022 | Redis 7 | ConsolidadoDiario.Worker        │
└──────────────────────────────────────────────────────────────┘
```

### Padrões de Projeto

- **Vertical Slice Architecture**: Cada feature é autossuficiente com suas próprias camadas
- **Event-Driven**: Comunicação assíncrona via eventos de domínio
- **CQRS Implícito**: Separação entre escrita (Lancamento) e leitura (Consolidado)
- **Idempotência**: Distributed lock com TTL para evitar duplicação
- **Clean Architecture**: Dependências apontam para o núcleo (Domain)

## 🛠️ Estrutura do Projeto

```
fluxo-de-caixa/
├── README.md (este arquivo)
├── SETUP_MIGRATIONS.md (guia de migrations)
├── docker-compose.yml (orquestração de serviços)
├── scripts/
│   ├── run-migrations.sh (Linux/Mac)
│   └── run-migrations.bat (Windows)
├── docs/
│   ├── arquitetura.md (decisões e C4 diagrams)
│   └── pontos-de-melhorias.md (roadmap)
├── Lacamento/
│   ├── FluxoCaixa.Lancamento.Api/ (Web API - Port 5000)
│   └── FluxoCaixa.Lancamento.Tests/ (30 testes unitários)
├── ConsolidadoDiario/
│   ├── entrypoint/
│   │   ├── FluxoCaixa.ConsolidadoDiario.Api/ (Web API - Port 5001)
│   │   └── FluxoCaixa.ConsolidadoDiario.Worker/ (Background Service)
│   ├── core/ (Domain + Application layers)
│   ├── infra/ (Data + Repository layers)
│   └── tests/ (22 testes unitários - 100% cobertura)
└── FluxoCaixa.Common/
    └── FluxoCaixa.Commons/ (Eventos e abstrações compartilhadas)
```

## 🚀 Como Executar

### Pré-requisitos

- **.NET 10 SDK**
- **Docker e Docker Compose**
- *(Opcional) SQL Server Management Studio ou DBeaver para inspecionar banco*

### Opção 1: Docker Compose (Recomendado - Quickstart)

```bash
# Navegue ao diretório do projeto
cd fluxo-de-caixa

# Inicie todos os serviços (SQL Server, RabbitMQ, Redis, APIs, Worker)
docker compose up -d

# Aguarde ~10 segundos e verifique a saúde
docker compose ps

# Aguarde até que ambos os containers terminem com sucesso
docker compose logs migrations-lancamento
docker compose logs migrations-consolidado

# ✅ Serviços disponíveis:
# - Lancamento API: http://localhost:5000/swagger/ui
# - Consolidado API: http://localhost:5001/swagger/ui  
# - RabbitMQ Management: http://localhost:15672 (guest/guest)
```

**Comandos úteis Docker Compose**:
```bash
docker compose ps                           # Ver status dos containers
docker compose logs -f lancamento-api       # Acompanhar logs
docker compose down                         # Parar todos os serviços
docker compose --profile migrations logs    # Ver logs de migrations
```

### Opção 2: Desenvolvimento Local

#### Setup da Infraestrutura

```bash
# Terminal 1: SQL Server (2022 Express Edition)
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=Your_strong_P@ssw0rd" \
  -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest

# Terminal 2: RabbitMQ (com Management UI)
docker run -d --hostname rabbitmq \
  -p 5672:5672 -p 15672:15672 \
  rabbitmq:3.12-management

# Terminal 3: Redis (Cache e Distributed Locks)
docker run -d -p 6379:6379 redis:7-alpine
```

#### Executar Migrations

```bash
cd fluxo-de-caixa

# Script helper (recomendado)
./scripts/run-migrations.sh all              # Linux/Mac
# ou
scripts\run-migrations.bat all               # Windows

# Ou manualmente:
dotnet ef database update --project Lacamento/FluxoCaixa.Lancamento.Api/FluxoCaixa.Lancamento.Api.csproj
dotnet ef database update --project ConsolidadoDiario/infra/FluxoCaixa.ConsolidadoDiario.Infra/FluxoCaixa.ConsolidadoDiario.Infra.csproj
```

#### Iniciar Aplicações

```bash
# Terminal 4: Lancamento API (registra transações)
cd fluxo-de-caixa/Lacamento/FluxoCaixa.Lancamento.Api
dotnet run
# → http://localhost:5000/swagger/ui

# Terminal 5: Consolidado API (consulta saldos)
cd fluxo-de-caixa/ConsolidadoDiario/entrypoint/FluxoCaixa.ConsolidadoDiario.Api
dotnet run
# → http://localhost:5001/swagger/ui

# Terminal 6: Consolidado Worker (processa eventos)
cd fluxo-de-caixa/ConsolidadoDiario/entrypoint/FluxoCaixa.ConsolidadoDiario.Worker
dotnet run
```

## 📊 Testes Unitários

```bash
# Executar todos os testes (52 testes no total)
dotnet test

# Cobertura:
# - ConsolidadoDiario.Tests: 22 testes (100% cobertura de regra de negócio)
# - Lancamento.Tests: 30 testes

# Projeto específico
dotnet test ConsolidadoDiario/tests/FluxoCaixa.ConsolidadoDiario.Tests
dotnet test Lacamento/FluxoCaixa.Lancamento.Tests
```

## 📚 Documentação Adicional

- **[Guia de Migrations](SETUP_MIGRATIONS.md)** - Detalhes técnicos sobre setup de database migrations
- **[Arquitetura Detalhada](docs/arquitetura.md)** - Decisões arquiteturais, C4 Level 1 & 2, componentes e fluxos de dados
- **[Pontos de Melhoria](docs/pontos-de-melhorias.md)** - Roadmap, otimizações de performance, observabilidade e segurança

## 🔐 Variáveis de Ambiente

| Variável | Padrão | Descrição |
|----------|--------|-----------|
| `ConnectionStrings:Lancamento` | `Server=sqlserver,1433;Database=FluxoCaixaLancamento;User Id=sa;Password=Your_strong_P@ssw0rd;` | Conexão SQL - Lancamento |
| `ConnectionStrings:ConsolidadoDiario` | `Server=sqlserver,1433;Database=FluxoCaixaConsolidadoDiario;User Id=sa;Password=Your_strong_P@ssw0rd;` | Conexão SQL - ConsolidadoDiario |
| `ConnectionStrings:RabbitMq` | `rabbitmq://guest:guest@rabbitmq:5672` | Conexão RabbitMQ |
| `ConnectionStrings:Redis` | `redis:6379` | Conexão Redis |
| `ASPNETCORE_ENVIRONMENT` | `Docker` | Ambiente (Development/Docker) |

## ⚠️ Troubleshooting

### "Connection refused" ao conectar no banco
```bash
docker compose ps sqlserver          # Verificar se está saudável
docker compose restart sqlserver     # Reiniciar se necessário
```

### "RabbitMQ connection failed"
```bash
docker compose logs rabbitmq         # Verificar logs
# Dashboard: http://localhost:15672 (guest/guest)
```

### Testes falhando localmente
```bash
dotnet clean && dotnet build         # Limpar cache
dotnet test                          # Tentar novamente
```

### Migration "No DbContext found"
Consulte [SETUP_MIGRATIONS.md](SETUP_MIGRATIONS.md) para detalhes sobre projetos e DbContext.

## 🏢 Stack Tecnológico

| Componente | Versão | Propósito |
|-----------|--------|----------|
| .NET | 10.0 | Runtime e framework |
| SQL Server | 2022 Express | Persistência de dados |
| RabbitMQ | 3.12 | Message broker (event-driven) |
| Redis | 7 | Cache e distributed locks |
| MassTransit | 8.2.3 | Abstração de messaging |
| Entity Framework Core | 10.0 | ORM |
| xUnit | - | Framework de testes |

## 🤝 Contribuindo

1. Crie um branch para sua feature: `git checkout -b feature/sua-feature`
2. Faça suas alterações e testes
3. Commit com mensagem descritiva: `git commit -m 'Add: descrição da feature'`
4. Push para o branch: `git push origin feature/sua-feature`
5. Abra um Pull Request

## 📄 Licença

Este projeto está sob licença MIT.

---

**Status**: ✅ Production Ready  
**Cobertura de Testes**: 100% (regra de negócio)  
**Desenvolvido com ❤️ usando .NET 10 e Clean Architecture**
