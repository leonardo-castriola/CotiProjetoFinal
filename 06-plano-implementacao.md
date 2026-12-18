# 06 — Plano de Implementação (Fases)

1. **Fase 1 — Infraestrutura Local (`docker-compose.yml`):** Subir SQL Server, MongoDB e RabbitMQ.
2. **Fase 2 — Solução & `Domain`:** Criar a solution, os projetos e as entidades `Fornecedor` e `Produto` + interfaces.
3. **Fase 3 — `Infrastructure` (SQL Server):** Criar `DataContext`, `Mappings`, repositórios e executar migrations CodeFirst.
4. **Fase 4 — `Application` & `API`:** Implementar DTOs, serviços, `FornecedoresController`, `ProdutosController`, Swagger, DI e CORS.
5. **Fase 5 — Mensageria, E-mail & `MongoDB`:** Implementar producer, consumer, envio de e-mail e persistência do log no MongoDB.
6. **Fase 6 — Frontend `Blazor`:** Criar projeto Blazor, serviços HTTP e páginas CRUD para Fornecedores e Produtos.
7. **Fase 7 — `Tests`:** Criar suíte com xUnit, FluentAssertions e Bogus.
8. **Fase 8 — GitHub, CI/CD & Cloud:** Publicar no GitHub, configurar GitHub Actions e fazer deploy no Azure (Azure SQL, MongoDB Atlas e CloudAMQP).