# 08 — Testes de Aceitação

- **TA01 — Fornecedor CRUD:** Deve cadastrar, listar, consultar por ID, atualizar e excluir um fornecedor via API e via Blazor.
- **TA02 — Produto CRUD:** Deve cadastrar, listar, consultar por ID, atualizar e excluir um produto vinculado a um fornecedor válido.
- **TA03 — Validação de Relacionamento:** Tentar cadastrar produto com `FornecedorId` inválido deve retornar erro de validação/404.
- **TA04 — Fluxo Assíncrono de E-mail:** Ao executar `POST /api/produtos`, a mensagem deve ser publicada no RabbitMQ/CloudAMQP e o consumer deve processar o envio de e-mail contendo os dados do produto.
- **TA05 — Persistência de Log NoSQL:** Após o envio do e-mail pelo consumer, deve existir um documento correspondente gravado no MongoDB.
- **TA06 — Suíte Automatizada:** Todos os testes em `Tests` (xUnit + FluentAssertions + Bogus) devem passar com `dotnet test`.