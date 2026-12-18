# 07 — Checklist de Tarefas

## Fase 1 — Infraestrutura
- [ ] Criar `docker-compose.yml` com SQL Server, MongoDB e RabbitMQ
- [ ] Validar containers ativos e conexão local

## Fase 2 — Domain
- [ ] Criar Solution e projetos (`API`, `Application`, `Domain`, `Infrastructure`, `Tests`, `Blazor`)
- [ ] Criar entidades `Fornecedor` e `Produto`
- [ ] Criar `IFornecedorRepository` e `IProdutoRepository`
- [ ] Criar `IFornecedorDomainService` e `IProdutoDomainService`

## Fase 3 — Infrastructure (SQL)
- [ ] Criar `DataContext` (EF Core)
- [ ] Criar `FornecedorMap` e `ProdutoMap`
- [ ] Criar `FornecedorRepository` e `ProdutoRepository`
- [ ] Gerar e aplicar migration inicial

## Fase 4 — Application & API
- [ ] Criar DTOs e Services para Fornecedor e Produto
- [ ] Criar `FornecedoresController` e `ProdutosController`
- [ ] Configurar Swagger, Injeção de Dependência e CORS

## Fase 5 — Mensageria & MongoDB
- [ ] Implementar producer RabbitMQ no cadastro de produto
- [ ] Implementar consumer para envio de e-mail padrão
- [ ] Configurar MongoDB e gravar log de cada e-mail enviado

## Fase 6 — Blazor
- [ ] Configurar `HttpClient` e serviços de API
- [ ] Criar páginas CRUD de Fornecedores
- [ ] Criar páginas CRUD de Produtos (com select de Fornecedores)

## Fase 7 — Testes
- [ ] Escrever testes com xUnit, FluentAssertions e Bogus

## Fase 8 — Deploy
- [ ] Subir repositório no GitHub
- [ ] Configurar Azure SQL, MongoDB Atlas e CloudAMQP
- [ ] Criar workflow GitHub Actions para deploy no Azure