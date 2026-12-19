# 07 — Checklist de Tarefas

## Fase 1 — Infraestrutura
- [x] Criar `docker-compose.yaml` com SQL Server, MongoDB e RabbitMQ
- [x] Validar containers ativos e conexão local

## Fase 2 — Domain
- [x] Criar Solution e projetos (`API`, `Application`, `Domain`, `Infrastructure`, `Tests`, `Blazor`)
- [x] Criar entidades `Fornecedor` e `Produto`
- [x] Criar `IFornecedorRepository` e `IProdutoRepository`
- [x] Criar `IFornecedorDomainService` e `IProdutoDomainService`

## Fase 3 — Infrastructure (SQL)
- [x] Criar `DataContext` (EF Core)
- [x] Criar `FornecedorMap` e `ProdutoMap`
- [x] Criar `FornecedorRepository` e `ProdutoRepository`
- [x] Gerar e aplicar migration inicial

## Fase 4 — Application & API
- [x] Criar DTOs e Services para Fornecedor e Produto
- [x] Criar `FornecedoresController` e `ProdutosController`
- [x] Configurar Swagger, Injeção de Dependência e CORS

## Fase 5 — Mensageria & MongoDB
- [x] Implementar producer RabbitMQ no cadastro de produto
- [x] Implementar consumer para envio de e-mail padrão
- [x] Configurar MongoDB e gravar log de cada e-mail enviado

## Fase 6 — Blazor
- [x] Configurar `HttpClient` e serviços de API
- [x] Criar páginas CRUD de Fornecedores
- [x] Criar páginas CRUD de Produtos (com select de Fornecedores)

## Fase 7 — Testes
- [x] Escrever testes com xUnit, FluentAssertions, Bogus e NSubstitute

## Fase 8 — Deploy
- [x] Subir repositório no GitHub
- [ ] Configurar Azure SQL, MongoDB Atlas e CloudAMQP
- [x] Criar workflow GitHub Actions para deploy no Azure
