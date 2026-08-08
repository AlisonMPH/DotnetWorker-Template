# .NET Worker Service — Template

Template de **Worker Service (.NET)** em **.NET 8 (LTS)** seguindo **Clean Architecture**, com suporte a **Windows Service**, **Azure Key Vault**, **NLog**, **Dapper** e **unit tests (xUnit + Moq)**.

Baseado no padrão de projetos de workers corporativos (consulta a bancos em loop, processamento de pendências e logging estruturado em console/arquivo).

---

## Visão geral

Um `Worker Service` é um processo de longa duração que executa trabalho em segundo plano. Este template organiza o código em camadas, deixando a **regra de negócio isolada** da **infraestrutura** e do **orquestrador (worker)**.

| Recurso | Descrição |
| --- | --- |
| **.NET 8 (LTS)** | Runtime estável com suporte de longo prazo |
| **Clean Architecture** | Domain, Application, Infrastructure, Shared e WorkerService |
| **Windows Service** | Instalável com `sc create` ou `New-Service` |
| **Azure Key Vault** | Segredos e connection strings em nuvem (opcional) |
| **NLog** | Logs em console + arquivo (com rotação), extensível para banco |
| **Dapper** | Micro-ORM leve com `UnitOfWork` / `DbSession` |
| **Configuração por ambiente** | `appsettings.shared.{AMBIENTE}.json` |
| **Testes** | xUnit + Moq cobrindo o serviço de aplicação |

---

## Arquitetura

```
┌──────────────────────────────────────────────────────────────┐
│                  Template.WorkerService                       │
│   (entry point: Program → ConfigureBuilder → DI)             │
│   ├── BackgroundServices/ExemploBackgroundService            │
│   └── Extensions/* (Application, Infrastructure, Windows)    │
├──────────────────────────────────────────────────────────────┤
│                       Template.Shared                         │
│   (infraestrutura comum a vários workers)                     │
│   ├── Extensions (config por ambiente, Key Vault, DB, NLog)  │
│   └── BackgroundServices/Base/BackgroundServiceBase          │
├──────────────────────────────────────────────────────────────┤
│                     Template.Application                      │
│   (casos de uso / regra de negócio)                           │
│   └── Services/*Service                                       │
├──────────────────────────────────────────────────────────────┤
│                    Template.Infrastructure                    │
│   (acesso a dados, logging)                                   │
│   ├── Persistence (Connections, Sessions, UnitsOfWork, Repos)│
│   └── Logging (NLog)                                          │
├──────────────────────────────────────────────────────────────┤
│                       Template.Domain                         │
│   (entidades e contratos)                                     │
│   ├── Entities                                                │
│   └── Interfaces (Repositories, Services, Sessions, UoW)     │
└──────────────────────────────────────────────────────────────┘
```

### Fluxo de execução

1. `Program.cs` cria o `HostApplicationBuilder` e chama `ConfigureBuilder()`.
2. `WorkerApplicationBuilderExtension` orquestra: **variáveis → infraestrutura → aplicação → Windows Service → hosted service**.
3. O `ExemploBackgroundService` cria um **escopo DI por iteração**, resolve o `IExemploService` e executa `ExecutarAsync`.
4. O serviço usa o **repositório** (Dapper) para ler e processar registros.
5. Exceções são tratadas pelo `BackgroundServiceExceptionHandler`, e o loop continua no próximo intervalo.

---

## Estrutura do projeto

```
DotnetWorker-Template/
├── Template.WorkerService/          # Entry point (executável)
│   ├── Program.cs
│   ├── Configuration.cs             # ServiceName + Ambiente
│   ├── appsettings.json
│   ├── appsettings.Development.json
│   ├── BackgroundServices/
│   │   └── ExemploBackgroundService.cs
│   └── Extensions/
│       ├── WorkerApplicationBuilderExtension.cs   # Orquestrador
│       ├── ApplicationBuilderExtension.cs         # DI da camada Application
│       └── InfrastructureBuilderExtension.cs      # DI da camada Infrastructure
├── Template.Application/            # Regra de negócio
│   └── Services/
│       ├── Base/ServiceBase.cs
│       └── ExemploService.cs
├── Template.Domain/                 # Entidades e contratos (sem dependências)
│   ├── Entities/
│   │   └── ExemploEntidade.cs
│   └── Interfaces/
│       ├── Persistence/
│       │   ├── Repositories/IExemploRepository.cs
│       │   ├── Sessions/IDbSession.cs
│       │   └── UnitsOfWork/IUnitOfWork.cs, IUnitOfWorkFactory.cs
│       └── Services/
│           ├── Base/IServiceBase.cs
│           └── IExemploService.cs
├── Template.Infrastructure/         # Acesso a dados e logging
│   ├── Logging/LoggingConfiguration.cs
│   └── Persistence/
│       ├── Connections/TemplateDatabaseConnection.cs
│       ├── Repositories/ExemploRepository.cs
│       ├── Sessions/DbSession.cs
│       └── UnitsOfWork/UnitOfWork.cs, UnitOfWorkFactory.cs
├── Template.Shared/                 # Infraestrutura reutilizável
│   ├── BackgroundServices/Base/BackgroundServiceBase.cs
│   ├── Extensions/ConfigurationBuilderExtension.cs
│   ├── Extensions/InfrastructureBuilderExtension.cs
│   ├── Handlers/BackgroundServiceExceptionHandler.cs
│   └── appsettings.shared.{DEV,UAT,PROD}.json
├── Template.Tests/                  # Testes de unidade
│   └── Services/ExemploServiceTests.cs
└── DotnetWorker-Template.sln
```

### Dependências entre projetos

```
WorkerService ──► Shared ──► Infrastructure ──► Domain
     │               │             ▲
     └─────► Application ──────────┘
                     │
                     └──────► Domain
Tests ──► Application, Domain
```

- **Domain**: não depende de nenhum projeto.
- **Infrastructure** → **Domain**.
- **Application** → **Domain** + **Infrastructure**.
- **Shared** → **Infrastructure** + **Domain**.
- **WorkerService** → todos.
- **Tests** → **Application** + **Domain**.

---

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (ou posterior — o SDK 9 também compila projetos `net8.0`)
- Visual Studio 2022 (opcional) ou VS Code
- Windows (para rodar como **Windows Service**; o build funciona em qualquer SO)

> Para desenvolvimento local não é necessário banco de dados ou Azure. O worker inicia, tenta processar e continua aguardando o próximo ciclo mesmo sem banco disponível.

---


## Configuração

### `appsettings.json` (base)

Configuração comum a todos os ambientes:

```json
{
  "Worker": {
    "IntervaloExecucaoSegundos": 300
  },
  "ConnectionStrings": {
    "TemplateDatabase": "Server=localhost;Database=TemplateDb;Integrated Security=True;TrustServerCertificate=True;"
  }
}
```

> Para não versionar connection strings reais, use **User Secrets** em desenvolvimento ou **Azure Key Vault** em UAT/PROD.

### Configuração por ambiente (`appsettings.shared.{AMBIENTE}.json`)

Os arquivos compartilhados ficam em `Template.Shared/` e são copiados para a saída da publicação. O ambiente é selecionado pela variável de ambiente **`ENV_AMBIENTE`**:

| `ENV_AMBIENTE` | Arquivo carregado | Seção do Key Vault |
| --- | --- | --- |
| (vazio) | apenas `appsettings.json` | — |
| `DEV` | `appsettings.shared.DEV.json` | `KeyVault:UAT` |
| `UAT` | `appsettings.shared.UAT.json` | `KeyVault:UAT` |
| `PROD` | `appsettings.shared.PROD.json` | `KeyVault:PRD` |

**Importante:** o nome da variável de ambiente é definido em `WorkerApplicationBuilderExtension.ConfigureVariables`.

Exemplo:

```powershell
$env:ENV_AMBIENTE = "DEV"
dotnet run --project Template.WorkerService
```

### Azure Key Vault (opcional)

Configure a seção `KeyVault` no `appsettings.shared.*.json`:

```json
"KeyVault": {
  "ReloadIntervalHours": 4,
  "UAT": {
    "KeyVaultUrl": "https://meu-keyvault-uat.vault.azure.net/"
  }
}
```

O template usa `DefaultAzureCredential` (managed identity, workload identity, Visual Studio, variáveis de ambiente). O Key Vault é **opcional** — se ausente ou sem permissão, o serviço continua funcionando.

### User Secrets (desenvolvimento)

```bash
cd Template.WorkerService
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:TemplateDatabase" "Server=localhost;Database=TemplateDb;Integrated Security=True;TrustServerCertificate=True;"
```

---

## Criando um novo worker

Para adicionar um novo processo de background, siga o padrão:

1. **Domain** — crie a entidade (`Entities/NovaEntidade.cs`) e os contratos:
   - `Interfaces/Persistence/Repositories/INovoRepository.cs`
   - `Interfaces/Services/INovoService.cs` (herdando `IServiceBase`)

2. **Infrastructure** — implemente o repositório com Dapper (`Persistence/Repositories/NovoRepository.cs`).

3. **Application** — implemente o serviço com a regra de negócio (`Services/NovoService.cs`).

4. **WorkerService** — crie o background service (`BackgroundServices/NovoBackgroundService.cs`) copiando o padrão do `ExemploBackgroundService`.

5. **DI** — registre tudo em `Extensions/ApplicationBuilderExtension.cs`:

```csharp
builder.Services.AddScoped<INovoRepository, NovoRepository>();
builder.Services.AddScoped<INovoService, NovoService>();
```

6. **Hosted service** — registre o novo worker em `Extensions/WorkerApplicationBuilderExtension.cs`:

```csharp
builder.Services.AddHostedService<NovoBackgroundService>();
```

### Padrões de worker

- **Em loop (agendado)** — `ExemploBackgroundService`: executa `IExemploService.ExecutarAsync` a cada `Worker:IntervaloExecucaoSegundos`.
- **Execução única** — `BackgroundServiceBase` (em `Template.Shared`): processa uma vez e encerra o serviço com `StopApplication()`.

---

## Executando localmente

```bash
dotnet restore
dotnet build
dotnet run --project Template.WorkerService
```

Para ver o processamento em ação, crie a tabela de exemplo:

```sql
CREATE TABLE EXEMPLO_TABELA (
    ID                BIGINT        NOT NULL,
    NOME              VARCHAR(100)  NULL,
    SITUACAO          CHAR(1)       NOT NULL DEFAULT 'P',
    DATA_SOLICITACAO  DATETIME      NOT NULL,
    DATA_PROCESSAMENTO DATETIME     NULL,
    TENTATIVAS        INT           NOT NULL DEFAULT 0,
    MENSAGEM_ERRO     VARCHAR(500)  NULL,
    CONSTRAINT PK_EXEMPLO PRIMARY KEY (ID)
);

INSERT INTO EXEMPLO_TABELA (ID, NOME, SITUACAO, DATA_SOLICITACAO)
VALUES (1, 'Registro de teste', 'P', GETDATE());
```

---

## Publicando e instalando como Windows Service

### Publicar

```bash
dotnet publish Template.WorkerService -c Release -o ./publish
```

### Instalar o serviço

```powershell
New-Service -Name "Template.WorkerService" `
  -BinaryPathName "C:\caminho\publish\Template.WorkerService.exe" `
  -DisplayName "Template Worker Service" `
  -StartupType Automatic

Start-Service -Name "Template.WorkerService"
```

> O pacote `Microsoft.Extensions.Hosting.WindowsServices` habilita `AddWindowsService()` (nome do serviço vem de `Configuration.ServiceName`).

---

## Testes

```bash
dotnet test
```

Os testes de unidade (`Template.Tests`) usam **xUnit + Moq** e cobrem o `ExemploService`. Para testar suas regras de negócio, não acesse banco de dados — use `Mock<IRepositorio>` e um logger `NullLogger<T>`.

---

## Logging (NLog)

A configuração NLog fica em `Template.Infrastructure/Logging/LoggingConfiguration.cs`:

- **Console** — todas as execuções.
- **Arquivo** — `{raiz}/{Servico}-{data}.log` com rotação (`MaxArchiveFiles`, `ArchiveAboveSize`). A raiz é definida em `NLog:File:Raiz`.

Para adicionar um target de banco de dados (como o projeto de referência), basta registrar um novo `Target` e adicionar a regra em `ConfigureNLog`.

O intervalo de execução e mensagens de log são configuráveis em `appsettings.json`.

---