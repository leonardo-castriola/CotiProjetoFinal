# 05 — Especificação do Frontend (Blazor)

## Objetivo
Fornecer uma interface web interativa em **Blazor** para operar os cadastros de Fornecedores e Produtos consumindo os endpoints REST definidos em `04-contratos-api.md`.

## Estrutura de Páginas & Rotas
- `/` — Dashboard simples com atalhos para Fornecedores e Produtos.
- `/fornecedores` — Listagem em tabela com botões de Editar e Excluir (com confirmação).
- `/fornecedores/cadastrar` — Formulário de criação (`Nome`).
- `/fornecedores/editar/{id:guid}` — Formulário de edição (`Id` oculto, `Nome`).
- `/produtos` — Listagem em tabela exibindo Nome, Preço, Quantidade, Fornecedor e ações (Editar/Excluir).
- `/produtos/cadastrar` — Formulário de criação (`Nome`, `Preco`, `Quantidade`, dropdown carregado de `/api/fornecedores`).
- `/produtos/editar/{id:guid}` — Formulário de edição com dropdown pré-selecionado no fornecedor atual.

## Requisitos Técnicos no Blazor
- Uso de `HttpClient` registrado via Injeção de Dependência apontando para a URL base da API.
- Modelos/ViewModels em português espelhando os contratos da API.
- Validação de formulários com `EditForm` + `DataAnnotationsValidator`.
- Feedback visual para sucesso/erro em todas as requisições HTTP (ex: alerta/banner ao cadastrar produto informando que a notificação foi enfileirada).