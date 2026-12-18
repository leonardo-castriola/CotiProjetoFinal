# 01 — Arquitetura da Solução

## Visão Geral
Aplicação full-stack baseada em **DDD (Domain-Driven Design)** para gestão de Fornecedores e Produtos, com disparo assíncrono de e-mails via mensageria, persistência de logs em NoSQL e interface web em **Blazor**.

## Camadas da Solução (.NET 10)
1. **Domain** — Entidades (`Fornecedor`, `Produto`), interfaces de repositório e interfaces de serviços de domínio.
2. **Application** — DTOs (Request/Response), serviços de aplicação, casos de uso e contratos de mensageria/logs.
3. **Infrastructure** — Persistência SQL Server (`EF Core CodeFirst`, `DataContext`, `Mappings`, `Migrations`), persistência MongoDB (logs de e-mail) e mensageria RabbitMQ/CloudAMQP + serviço SMTP.
4. **API** — ASP.NET Core Web API (`FornecedoresController`, `ProdutosController`), Swagger, Injeção de Dependência e CORS.
5. **Blazor (Frontend)** — Interface web em Blazor para consumo da API (CRUD de Fornecedores e Produtos).
6. **Tests** — Testes unitários/integração com **xUnit**, **FluentAssertions** e **Bogus**.

## Fluxo de Mensageria e Log
`Blazor -> API -> Application -> Domain -> SQL Server`
Ao cadastrar um `Produto`:
`API/Application -> Publica evento no RabbitMQ/CloudAMQP -> Consumer lê a fila -> Envia e-mail padrão (ex: sergio.coti@gmail.com) -> Grava log no MongoDB`.

## Ambientes
- **Local (`docker-compose.yml`):** SQL Server, MongoDB e RabbitMQ (com painel de gerenciamento).
- **Cloud (Produção):**
  - API: Azure App Service (pipeline via GitHub Actions).
  - SQL Server: Azure SQL Database.
  - MongoDB: MongoDB Atlas.
  - Mensageria: CloudAMQP.