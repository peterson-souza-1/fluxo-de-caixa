# Arquitetura do Fluxo de Caixa

## 📐 Decisões Arquiteturais

### 1. Vertical Slice Architecture

#### Por que?

- **Independência de Features**: Cada funcionalidade (Lancamento, ConsolidadoDiario) é completamente autossuficiente com suas próprias camadas (API, Application, Domain, Infrastructure)
- **Equipes Autônomas**: Times podem trabalhar em features sem dependências circulares, permitindo paralelização do desenvolvimento
- **Escalabilidade Horizontal**: Fácil adicionar novas features sem afetar as existentes
- **Deployabilidade Independente**: Cada slice pode ser versionado e deployado separadamente

#### Benefícios na Estruturação do Projeto

**Estrutura Clara e Modular**:
- Não há confusão sobre onde colocar novo código - tudo pertence a uma feature
- Reduz a necessidade de refatoração quando features crescem
- Facilita onboarding de novos desenvolvedores (visualizam o escopo de uma feature facilmente)

**Manutenibilidade**:
- Mudanças em uma feature não impactam outras
- Testes unitários são isolados por feature
- Debugging é mais simples com contexto limitado

**Escalabilidade do Time**:
- Múltiplos times podem trabalhar em features diferentes sem conflicts
- Cada feature tem seu próprio ciclo de vida
- Facilita code reviews focados

#### Estrutura Visual

```mermaid
graph TB
    subgraph Lancamento["📝 Vertical Slice: Lancamento"]
        L_API["API Layer<br/>Endpoints REST"]
        L_APP["Application Layer<br/>Use Cases & Handlers"]
        L_DOM["Domain Layer<br/>Entities & Rules"]
        L_INF["Infrastructure Layer<br/>DbContext & Repositories"]
        L_API --> L_APP
        L_APP --> L_DOM
        L_APP --> L_INF
    end
    
    subgraph Consolidado["📊 Vertical Slice: ConsolidadoDiario"]
        C_API["API Layer<br/>Endpoints REST"]
        C_APP["Application Layer<br/>Use Cases & Handlers"]
        C_DOM["Domain Layer<br/>Entities & Rules"]
        C_INF["Infrastructure Layer<br/>DbContext & Repositories"]
        C_WORKER["Background Service<br/>Event Consumer"]
        C_API --> C_APP
        C_APP --> C_DOM
        C_APP --> C_INF
        C_WORKER --> C_APP
    end
    
    subgraph Shared["🔄 Shared (Commons)"]
        EVENTS["Events"]
        ABSTRACTIONS["Abstractions"]
        DTOS["DTOs"]
    end
    
    Lancamento -.->|depends on| Shared
    Consolidado -.->|depends on| Shared
```

### 2. Event-Driven Communication

#### Por que?

- **Desacoplamento**: Lancamento não conhece ConsolidadoDiario; apenas publica eventos
- **Escalabilidade**: Múltiplos subscribers podem processar o mesmo evento
- **Resiliência**: Falhas são isoladas por componente; filas garantem entrega eventual
- **Auditoria**: Todos os eventos ficam registrados para análise histórica

#### Fluxo de Eventos

```mermaid
sequenceDiagram
    actor User
    participant API as Lancamento API
    participant RabbitMQ
    participant Worker as Consolidado Worker
    participant DB as SQL Server
    participant Redis
    
    User->>API: POST /lancamentos
    activate API
    API->>DB: Salva Lancamento
    API->>RabbitMQ: Publica LancamentoCriadoEvent
    deactivate API
    
    RabbitMQ->>Worker: Entrega evento
    activate Worker
    Worker->>Redis: Tenta criar Lock
    alt Lock criado (primeira vez)
        Worker->>DB: Calcula SaldoDiario
        Worker->>DB: Persiste SaldoDiario
        Worker->>Redis: Remove Lock
    else Lock já existe (retry)
        Worker->>Worker: Descarta (idempotência)
    end
    deactivate Worker
```

### 3. Clean Architecture Principles

```mermaid
graph TB
    subgraph "Clean Architecture Layers"
        direction TB
        API["🌐 API/Presentation Layer<br/>Endpoints, DTOs, Mappers"]
        APP["⚙️ Application Layer<br/>Use Cases, Handlers, Orquestração"]
        DOM["💎 Domain Layer<br/>Entities, Rules, Business Logic"]
        INF["🔧 Infrastructure Layer<br/>EF Core, RabbitMQ, Redis"]
    end
    
    API -->|depends on| APP
    APP -->|depends on| DOM
    INF -->|implements| APP
    INF -->|implements| DOM
    
    style DOM fill:#FFE4B5
    style APP fill:#E6F3FF
    style API fill:#FFE4E1
    style INF fill:#E8F5E9
```

**Princípio Fundamental**: Dependências apontam SEMPRE para o centro (Domain)
- Domain não depende de nada
- Application depende apenas de Domain
- Infrastructure implementa interfaces de Application e Domain
- API consome Application e Domain

### 4. Idempotência com Distributed Locks

#### Problema Resolvido

Se um evento é entregue duas vezes (network retry, reprocessing), sem idempotência o saldo seria calculado incorretamente, levando a inconsistência de dados.

#### Solução Implementada

```
Lock Key: "lancamento-{correlationId}"
TTL: 5 minutos
Suporte: Redis (distribuído e rápido)
```

**Fluxo**:
1. Worker tenta criar lock no Redis
2. Se lock já existe → retorna sem processar (evento já foi processado)
3. Se lock criado com sucesso → processa SaldoDiario
4. Ao finalizar → remove lock para permitir reprocessamento após falha

**Garantia**: Exatamente uma vez (exactly-once semantics)

### 5. Append-Only Pattern (Performance)

#### Justificativa por Performance

**Operações INSERT são mais rápidas que UPDATE**:
- Insert: apenas agrega ao final da tabela/índice
- Update: busca o registro, modifica, reindexação pode ser necessária
- Em workloads de consolidação diária, é melhor inserir novo registro que atualizar

**Eliminação de Locks de Escrita**:
- Append-only permite múltiplas escritas simultâneas sem contenção
- Updates causam locks que bloqueiam outras operações

**Cache Eficiente**:
- Registros novos não afetam cache de leitura existente
- Ideal para queries que consultam "último saldo" (ORDER BY DESC LIMIT 1)

#### Implementação

Na tabela `SaldoDiarios`:
- Novo lançamento do dia → novo INSERT de SaldoDiario
- Não há UPDATE de registros existentes
- Query mais recente por data fornece o saldo consolidado atual
- Histórico completo disponível para auditoria

---

## 🔗 C4 Model - Level 1 (Context)

```mermaid
graph TB
    User["👤 Usuario/Sistema<br/>Registra lançamentos<br/>Consulta saldo"]
    
    subgraph System["Fluxo de Caixa System"]
        LancAPI["Lancamento API<br/>(Port 5000)"]
        ConsolidAPI["Consolidado API<br/>(Port 5001)"]
        Worker["Consolidado Worker"]
    end
    
    subgraph External["Sistemas Externos"]
        MSSQL["📦 SQL Server 2022"]
        RABBITMQ["📨 RabbitMQ"]
        REDIS["⚡ Redis"]
    end
    
    User -->|HTTP| LancAPI
    User -->|HTTP| ConsolidAPI
    LancAPI -->|Publish| RABBITMQ
    Worker -->|Subscribe| RABBITMQ
    LancAPI -.->|Read/Write| MSSQL
    ConsolidAPI -.->|Read| MSSQL
    Worker -.->|Read/Write| MSSQL
    Worker -.->|Lock/Unlock| REDIS
```

---

## 🏢 C4 Model - Level 2 (Container)

```mermaid
graph TB
    User["👤 Cliente HTTP"]
    
    subgraph Docker["🐳 Docker Environment"]
        subgraph Lancamento["Lancamento Slice"]
            L_API["API Container<br/>Minimal API<br/>Program.cs"]
            L_DB["DbContext<br/>LancamentoDbContext"]
        end
        
        subgraph Consolidado["Consolidado Slice"]
            C_API["API Container<br/>Minimal API<br/>Program.cs"]
            C_WORKER["Worker Container<br/>Background Service"]
            C_DB["DbContext<br/>ConsolidadoDiarioDbContext"]
        end
        
        subgraph MessageBus["Message Bus"]
            QUEUE["RabbitMQ Queues<br/>LancamentoCriadoEvent"]
        end
        
        subgraph Data["Data Layer"]
            MSSQL["SQL Server 2022<br/>Databases:<br/>FluxoCaixaLancamento<br/>FluxoCaixaConsolidadoDiario"]
            CACHE["Redis 7<br/>Distributed Locks<br/>Session Cache"]
        end
    end
    
    User -->|HTTP GET/POST| L_API
    User -->|HTTP GET| C_API
    
    L_API -->|Salva| L_DB
    L_API -->|Publica| QUEUE
    
    QUEUE -->|Consome| C_WORKER
    C_WORKER -->|Lê/Escreve| C_DB
    C_WORKER -->|Lock/Unlock| CACHE
    
    C_API -->|Consulta| C_DB
    
    L_DB -->|Conecta| MSSQL
    C_DB -->|Conecta| MSSQL
    
    style Lancamento fill:#FFE4E1
    style Consolidado fill:#E6F3FF
    style MessageBus fill:#FFF9E6
    style Data fill:#E8F5E9
```

---

## 📊 Fluxos Principais

### Fluxo: Registrar Lançamento

```mermaid
flowchart TD
    A["📨 HTTP POST /lancamentos"] --> B["Validação de Request"]
    B --> C["Criar Lançamento Entity"]
    C --> D["Salvar em SQL Server"]
    D --> E["Publica LancamentoCriadoEvent"]
    E --> F["Retorna 201 Created"]
    F --> G["📬 Evento enviado para RabbitMQ"]
    G --> H["⏳ Worker aguarda consumo"]
```

### Fluxo: Consolidar Saldo (com Idempotência)

```mermaid
flowchart TD
    A["📨 RabbitMQ recebe evento"] --> B["Enfileira para Worker"]
    B --> C["Worker consome evento"]
    C --> D["Extrai correlationId"]
    D --> E{"Tenta criar lock<br/>Redis?"}
    E -->|Sucesso| F["Calcula SaldoDiario"]
    E -->|Falha - já existe| G["Descarta<br/>já foi processado"]
    F --> H["Persiste SaldoDiario"]
    H --> I["Remove lock"]
    I --> J["✅ Processamento concluído"]
    G --> K["✅ Idempotência garantida"]
```

### Fluxo: Consultar Saldo

```mermaid
flowchart TD
    A["🔍 HTTP GET /saldo"] --> B["Valida período"]
    B --> C{"Data início<br/>≤ Data fim?"}
    C -->|Inválido| D["❌ 400 Bad Request"]
    C -->|Válido| E["Query SaldoDiarios"]
    E --> F["Agrupa por data"]
    F --> G["Calcula totalizadores"]
    G --> H["Retorna JSON"]
```

---

## 🧩 Componentes Principais

### Lancamento Aggregate

**Responsabilidades**:
- Validação de negócio (valor > 0)
- Factory para construção segura
- Imutabilidade após criação
- Geração de evento de domínio

**Campos**:
- Id (Guid)
- Descricao (string)
- Valor (decimal)
- Tipo (entrada/saida)
- DataCriacao (DateTime)

---

### SaldoDiario Entity

**Responsabilidades**:
- Cálculo de saldo consolidado por dia
- Rastreamento via CorrelationId
- Agregação de entradas/saídas

**Campos**:
- Id (Guid)
- Data (DateTime)
- Entradas (decimal)
- Saidas (decimal)
- Saldo (decimal) = Entradas - Saidas
- CorrelationId (string)
- DataCriacao (DateTime)

---

### Event: LancamentoCriadoEvent

**Propósito**: Comunicação entre Lancamento.Api e ConsolidadoDiario.Worker

**Fluxo**:
1. Lancamento.Api publica ao criar lançamento
2. RabbitMQ entrega para ConsolidadoDiario.Worker
3. Worker consome e consolida saldo

**Garante**: Event Sourcing e auditoria

---

## 💾 Persistência e Dados

### SQL Server Tables

#### Lancamentos
- Tabela: `Lancamentos`
- Índice: clustered em `Id`
- Queries: INSERT frequentes, poucos SELECTs
- Retenção: Histórico completo

#### SaldoDiarios
- Tabela: `SaldoDiarios`
- Índice: clustered em `Id` + non-clustered em `Data` (DESC)
- Queries: INSERT + SELECT últimas por data
- Retenção: Append-only (performance)

### Redis Usage

**Distributed Locks**:
```
Pattern: "lancamento-{correlationId}"
TTL: 5 minutos
Tipo: String (exists/delete)
```

**Benefit**: Previne duplicação de processamento

---

## 🔐 Padrões de Segurança

1. **Input Validation**: Todas as requests validadas antes de processamento
2. **Correlation ID**: Rastreamento end-to-end de transações
3. **Idempotência**: Distributed locks evitam processamento duplicado
4. **Error Handling**: Exceções capturadas e logadas com contexto
5. **Database Isolation**: SQL Server com contas separadas por banco

---

## 📈 Escalabilidade

### Horizontal Scaling

**Stateless APIs**:
- Múltiplas instâncias de Lancamento.Api podem rodar em paralelo
- Load balancing distribui requisições
- Sem compartilhamento de estado local

**Event Broadcasting**:
- RabbitMQ distribui eventos para múltiplos workers
- Cada worker processa independentemente
- Garantia de entrega via requeue automático

### Vertical Scaling

**Database Optimization**:
- Índices em `Data` de SaldoDiario para queries rápidas
- Append-only reduz contenção de locks
- Connection pooling automático via EF Core

**Cache Layer**:
- Redis para locks distribuídos (operações em μs)
- Evita múltiplas consultas ao banco

---

## 🎯 Trade-offs Arquiteturais

| Decisão | Benefício | Custo |
|---------|-----------|-------|
| Event-Driven | Desacoplamento, escalabilidade | Eventual consistency |
| Distributed Locks | Idempotência garantida | Overhead de Redis |
| Append-Only | Performance de writes | Mais storage a longo prazo |
| Vertical Slice | Autonomia de teams | Duplicação de patterns |
| Minimal APIs | Simplicidade, performance | Menos structure do ASP.NET traditional |

---

## 🚀 Próximas Evoluções

Para melhorias futuras, consulte [pontos-de-melhorias.md](pontos-de-melhorias.md):
- Autenticação com Keycloak
- Event Sourcing completo
- CQRS separation
- Saga Pattern para transações complexas
- Kubernetes deployment

