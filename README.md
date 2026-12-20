# CotiProjetoFinal

Aplicação full-stack baseada em **DDD (Domain-Driven Design)** com **.NET 10** para gestão de **Fornecedores** e **Produtos**, com disparo assíncrono de e-mails via mensageria, persistência de logs em NoSQL e interface web em **Blazor**.

## Visão Geral da Arquitetura

A solução segue o padrão DDD organizada nas seguintes camadas:

- **CotiProjetoFinal.Domain** — Entidades de domínio (`Fornecedor`, `Produto`), interfaces de repositório e serviços de domínio.
- **CotiProjetoFinal.Application** — DTOs (Request/Response), serviços de aplicação, casos de uso e contratos de mensageria/logs.
- **CotiProjetoFinal.Infrastructure** — Persistência em SQL Server (EF Core Code-First, `DataContext`, `Mappings`, `Migrations`), persistência de logs no MongoDB, mensageria com RabbitMQ/CloudAMQP e envio de e-mails (SMTP).
- **CotiProjetoFinal.API** — ASP.NET Core Web API (`FornecedoresController`, `ProdutosController`), Swagger, Injeção de Dependência e CORS.
- **CotiProjetoFinal.Blazor** — Interface web em Blazor para consumo da API (CRUD de Fornecedores e Produtos).
- **CotiProjetoFinal.Tests** — Testes unitários e de integração com **xUnit**, **FluentAssertions**, **Bogus** e **NSubstitute**.

### Fluxo de Mensageria e Logs

```text
Blazor -> API -> Application -> Domain -> SQL Server
```

Ao cadastrar um `Produto`:

```text
API / Application -> RabbitMQ / CloudAMQP -> Consumer -> Envio de E-mail (SMTP) -> Log no MongoDB
```

## Tecnologias Utilizadas

- **.NET 10** / **ASP.NET Core Web API**
- **Entity Framework Core** + **SQL Server** (local via Docker / Azure SQL Database em produção)
- **MongoDB** (local via Docker / MongoDB Atlas em produção)
- **RabbitMQ** (local via Docker / CloudAMQP em produção)
- **Blazor** (Frontend)
- **xUnit**, **FluentAssertions**, **Bogus** e **NSubstitute** (Testes)
- **Docker Compose** (Infraestrutura local)
- **GitHub Actions** + **Azure App Service** (Deploy contínuo)

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (para subir SQL Server, MongoDB e RabbitMQ localmente)

## Como Executar Localmente

### 1. Subir a infraestrutura (Docker)

```bash
docker compose -f docker-compose.yaml up -d
```

### 2. Restaurar, compilar e aplicar as migrations

```bash
dotnet restore
dotnet build
dotnet ef database update --project CotiProjetoFinal.Infrastructure --startup-project CotiProjetoFinal.API
```

### 3. Executar a API

```bash
dotnet run --project CotiProjetoFinal.API
```

Após iniciar, o Swagger estará disponível em `http://localhost:5226/swagger`.

### 4. Executar o Frontend (Blazor)

```bash
dotnet run --project CotiProjetoFinal.Blazor
```

### 5. Executar os testes

```bash
dotnet test
```

## Documentação do Projeto

A especificação e o acompanhamento do projeto estão organizados nos documentos na raiz do repositório:

| Documento | Descrição |
| --- | --- |
| [01-arquitetura.md](01-arquitetura.md) | Arquitetura da solução, camadas e ambientes |
| [02-requisitos.md](02-requisitos.md) | Requisitos funcionais e não funcionais |
| [03-regras-negocio.md](03-regras-negocio.md) | Regras de negócio de Fornecedores e Produtos |
| [04-contratos-api.md](04-contratos-api.md) | Contratos e endpoints da Web API |
| [05-especificacao-blazor.md](05-especificacao-blazor.md) | Especificação da interface Blazor |
| [06-plano-implementacao.md](06-plano-implementacao.md) | Ordem e plano de implementação |
| [07-tarefas.md](07-tarefas.md) | Checklist de tarefas por fase |
| [08-testes-aceitacao.md](08-testes-aceitacao.md) | Critérios e testes de aceitação |
| [09-diagnostico.md](09-diagnostico.md) | Registro de diagnósticos e falhas |

## Status do Desenvolvimento

- [x] Estrutura inicial da solução e projetos DDD (`.API`, `.Application`, `.Domain`, `.Infrastructure`, `.Tests`)
- [x] Configuração inicial do `docker-compose.yaml` e documentação base
- [x] Implementação da camada `Domain` (`Fornecedor`, `Produto`, repositórios e serviços de domínio)
- [x] Implementação da camada `Infrastructure` (SQL Server, `DataContext`, `Mappings`, `Repositories` e `Migrations`)
- [x] Implementação das camadas `Application` e `API` (DTOs, Services, Controllers, Swagger, DI e CORS)
- [x] Integração de mensageria (RabbitMQ com conexão Singleton, DLQ e suporte a CloudAMQP), envio de e-mail (SMTP) e logs (MongoDB)
- [x] Frontend em Blazor (CRUD de Fornecedores e Produtos)
- [x] Testes automatizados (`FornecedorAppServiceTests`, `ProdutoAppServiceTests` e `DomainServicesTests` com xUnit, FluentAssertions, Bogus e NSubstitute)
- [x] Pipeline CI/CD no GitHub Actions (`.github/workflows/deploy-azure.yml`) e configurações de produção (`appsettings.Production.json`)
- [x] Provisionamento e deploy em nuvem concluídos (Azure App Service API + Blazor, Azure SQL, MongoDB Atlas e CloudAMQP)
