# CotiProjetoFinal

[![CI/CD — Azure App Service](https://github.com/leonardo-castriola/CotiProjetoFinal/actions/workflows/deploy-azure.yml/badge.svg)](https://github.com/leonardo-castriola/CotiProjetoFinal/actions/workflows/deploy-azure.yml)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Blazor](https://img.shields.io/badge/Blazor-Interactive%20Server-512BD4?logo=blazor&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)
[![Azure](https://img.shields.io/badge/Azure-App%20Service%20%2B%20SQL-0078D4?logo=microsoftazure&logoColor=white)](https://azure.microsoft.com/)
[![RabbitMQ](https://img.shields.io/badge/RabbitMQ-CloudAMQP%20%2B%20DLQ-FF6600?logo=rabbitmq&logoColor=white)](https://www.rabbitmq.com/)
[![MongoDB](https://img.shields.io/badge/MongoDB-Atlas-47A248?logo=mongodb&logoColor=white)](https://www.mongodb.com/atlas)
[![License: MIT](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

Aplicação full-stack baseada em **DDD (Domain-Driven Design)** com **.NET 10** para gestão de **Fornecedores** e **Produtos**, com mensageria assíncrona (**RabbitMQ / CloudAMQP** com **Polly Retry** e **DLQ**), persistência de logs em **MongoDB**, **Health Checks**, tratamento global de erros (**ProblemDetails RFC 7807**) e interface web moderna em **Blazor**.

## Visão Geral da Arquitetura

```mermaid
flowchart LR
    Blazor["CotiProjetoFinal.Blazor<br/>(Interactive Server · Dashboard, CRUD e Logs)"] -->|HTTP JSON + CORS| API["CotiProjetoFinal.API<br/>(Controllers · Swagger · /health · ProblemDetails)"]
    API --> App["CotiProjetoFinal.Application<br/>(AppServices Async · DTOs)"]
    App --> Domain["CotiProjetoFinal.Domain<br/>(Entidades · Domain Services · Interfaces)"]
    Domain --> SQL["SQL Server / Azure SQL<br/>(EF Core Code-First · Auto-Seed)"]
    App -->|async · Persistent| Producer["RabbitMQProducer<br/>(Singleton Connection)"]
    Producer --> MainQ["RabbitMQ / CloudAMQP<br/>produtos-cadastrados"]
    MainQ --> Consumer["ProdutoCadastradoConsumer<br/>(Polly Retry 3x · BasicQos=10)"]
    MainQ -.->|BasicNack requeue:false| DLQ["DLX / DLQ<br/>produtos-cadastrados-dlq"]
    Consumer --> Email["EmailService<br/>(SMTP / Simulação)"]
    Consumer --> Mongo["MongoDB / Atlas<br/>(IMongoClient Singleton · EmailLogs)"]
    API -->|GET /api/logs| Mongo
```

A solução segue o padrão DDD organizada nas seguintes camadas:

- **CotiProjetoFinal.Domain** — Entidades de domínio (`Fornecedor`, `Produto`), interfaces de repositório e serviços de domínio (`FornecedorDomainService`, `ProdutoDomainService`).
- **CotiProjetoFinal.Application** — DTOs (Request/Response), serviços de aplicação assíncronos e contratos de mensageria/logs.
- **CotiProjetoFinal.Infrastructure** — Persistência assíncrona em SQL Server (EF Core Code-First, `DataContext`, `DatabaseSeeder`, `Mappings`, `Migrations`), logs no MongoDB (`IMongoClient` Singleton), mensageria com RabbitMQ/CloudAMQP (`RabbitMQConnectionProvider`, `Polly` Retry + DLQ), envio de e-mails (SMTP) e Health Checks.
- **CotiProjetoFinal.API** — ASP.NET Core Web API (`FornecedoresController`, `ProdutosController`, `LogsController`), `GlobalExceptionHandler` (`ProblemDetails`), `/health`, paginação/busca (`?busca=&pagina=&tamanho=`), Swagger, DI e CORS por ambiente.
- **CotiProjetoFinal.Blazor** — Interface web moderna em Blazor Interactive Server com Dashboard de KPIs, CRUD completo de Fornecedores e Produtos (busca em tempo real, modais de confirmação e toasts) e tela de **Logs de E-mail (MongoDB)**.
- **CotiProjetoFinal.Tests** — **30 testes automatizados** (unitários e de integração com `WebApplicationFactory`) usando **xUnit**, **FluentAssertions**, **Bogus** e **NSubstitute**.

## Tecnologias Utilizadas

- **.NET 10** / **ASP.NET Core Web API** (`async/await`, `IExceptionHandler`, `ProblemDetails`, `HealthChecks`)
- **Entity Framework Core** + **SQL Server** (Docker local / **Azure SQL Database** em produção)
- **MongoDB** (Docker local / **MongoDB Atlas** em produção)
- **RabbitMQ** + **Polly** (Docker local / **CloudAMQP** em produção, com Retry Exponencial + DLQ)
- **Blazor Interactive Server** (Bootstrap 5 + Bootstrap Icons)
- **xUnit**, **FluentAssertions**, **Bogus**, **NSubstitute** e **WebApplicationFactory** (Testes Unitários e de Integração)
- **Docker Compose** (Infraestrutura local)
- **GitHub Actions** + **Azure App Service** (CI/CD contínuo)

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

- **Swagger:** `http://localhost:5226/swagger`
- **Health Check:** `http://localhost:5226/health`
- **Logs de E-mail (MongoDB):** `http://localhost:5226/api/logs`

### 4. Executar o Frontend (Blazor)

```bash
dotnet run --project CotiProjetoFinal.Blazor
```

### 5. Executar os testes (unitários + integração)

```bash
dotnet test
```

## Documentação do Projeto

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

- [x] Estrutura inicial da solução e projetos DDD (`.API`, `.Application`, `.Domain`, `.Infrastructure`, `.Blazor`, `.Tests`)
- [x] Configuração do `docker-compose.yaml` e documentação base
- [x] Camada `Domain` (`Fornecedor`, `Produto`, repositórios e Domain Services assíncronos)
- [x] Camada `Infrastructure` (SQL Server, `DataContext`, `DatabaseSeeder`, `Mappings`, `Repositories`, `Migrations` e Health Checks)
- [x] Camadas `Application` e `API` (`async/await`, paginação/busca, `ProblemDetails`, `/health`, `/api/logs`, Swagger, DI e CORS)
- [x] Mensageria (RabbitMQ com conexão Singleton, Polly Retry + DLQ e suporte a CloudAMQP), SMTP e logs no MongoDB
- [x] Frontend em Blazor (Dashboard KPIs, CRUD de Fornecedores/Produtos e Histórico de E-mails do MongoDB)
- [x] Testes automatizados (23 unitários + 7 de integração com `WebApplicationFactory`)
- [x] Pipeline CI/CD no GitHub Actions (`.github/workflows/deploy-azure.yml`) e deploy em nuvem no Azure App Service

## Licença

Distribuído sob a licença **MIT**. Consulte [LICENSE](LICENSE) para mais informações.
