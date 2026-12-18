# 03 — Regras de Negócio

## Entidades (`/Entities`)
- **Fornecedor:**
  - `Id`: `Guid` (gerado automaticamente na criação).
  - `Nome`: `string` (obrigatório).
- **Produto:**
  - `Id`: `Guid` (gerado automaticamente na criação).
  - `Nome`: `string` (obrigatório).
  - `Preco`: `decimal` (obrigatório, maior que zero).
  - `Quantidade`: `int` (obrigatório, não negativo).
  - `FornecedorId`: `Guid` (obrigatório, deve referenciar um fornecedor existente).

## Relacionamento
- `1` **Fornecedor** possui `*` **Produtos** (`1:N`).

## Regras de Operação
- **RN01:** Não é permitido cadastrar ou atualizar um `Produto` com `FornecedorId` inexistente.
- **RN02:** Não é permitido excluir ou consultar um registro (`Fornecedor` ou `Produto`) inexistente (retornar `404 Not Found`).
- **RN03:** O disparo de e-mail ao cadastrar produto deve ocorrer **de forma assíncrona** via mensageria, sem travar a resposta da API caso o servidor SMTP demore.
- **RN04:** Todo e-mail enviado com sucesso pelo consumidor da fila deve gerar imediatamente um registro de histórico no **MongoDB** contendo destinatário, assunto, dados do produto e data/hora do envio.