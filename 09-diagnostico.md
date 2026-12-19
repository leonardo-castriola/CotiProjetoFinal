# 09 — Diagnóstico e Registro de Problemas

Espaço reservado para documentar erros encontrados durante o desenvolvimento manual, suas causas e resoluções.

| Data | Camada | Problema / Erro | Causa Raiz | Solução Aplicada |
| :--- | :--- | :--- | :--- | :--- |
| 2026-12-19 | Infrastructure / SQL | `SqlException (Error Number: 4060): Cannot open database "CotiProjetoFinal"` | Banco de dados ainda não criado no container SQL Server antes da execução da API | Executar `dotnet ef database update --project CotiProjetoFinal.Infrastructure --startup-project CotiProjetoFinal.API` |
| 2026-12-19 | Infrastructure / MongoDB | URI do MongoDB com caractere `@` literal na senha (`AdminPassword@123`) | Falta de URL-encoding na senha e parâmetro `authSource=admin` | Atualizado `MongoDBSettings:ConnectionString` em `appsettings.json` para `mongodb://admin:AdminPassword%40123@localhost:27017/?authSource=admin` |
| 2026-12-19 | Infrastructure / RabbitMQ | Consumer sem retry no startup e sem `BasicNack` em erro | Conexão direta no `ExecuteAsync` sem tolerância à indisponibilidade inicial e exceções engolidas sem Nack | Adicionado loop de retry com intervalo de 5s na conexão inicial e `BasicNackAsync(..., requeue: false)` no `catch` de `ProdutoCadastradoConsumer` |
| 2026-12-19 | API / Domain | Erro `500` ao excluir fornecedor com produtos vinculados | `DeleteBehavior.Restrict` disparava `DbUpdateException` não tratada | Adicionado `PossuiProdutos` em `IFornecedorRepository`, validação em `FornecedorAppService.Excluir` e retorno `409 Conflict` em `FornecedoresController` |
| 2026-12-19 | Blazor | Botões `@onclick` e `EditForm` sem interatividade e rota `/produtos/editar/{id}` ausente | `<Routes />` sem `@rendermode="InteractiveServer"` e ausência de `EditarProduto.razor` | Habilitado `@rendermode="InteractiveServer"` em `App.razor`, movidas páginas de produto para `Components/Pages/Produtos/` e criado `EditarProduto.razor` |
