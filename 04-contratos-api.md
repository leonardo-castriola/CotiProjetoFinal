# 04 — Contratos da API

Base URL local configurada no `launchSettings.json`. CORS liberado para a origem do frontend Blazor.

## `FornecedoresController` (`/api/fornecedores`)
| Método | Rota | Request Body | Response Esperado |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/fornecedores` | `{ "nome": "string" }` | `201 Created` / `200 OK` |
| `PUT` | `/api/fornecedores` | `{ "id": "guid", "nome": "string" }` | `200 OK` |
| `DELETE` | `/api/fornecedores/{id}` | — | `200 OK` / `204 No Content` |
| `GET` | `/api/fornecedores` | — | `200 OK` (lista) |
| `GET` | `/api/fornecedores/{id}` | — | `200 OK` (objeto) / `404` |

## `ProdutosController` (`/api/produtos`)
| Método | Rota | Request Body | Response Esperado |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/produtos` | `{ "nome": "string", "preco": 0.00, "quantidade": 0, "fornecedorId": "guid" }` | `201 Created` / `200 OK` |
| `PUT` | `/api/produtos` | `{ "id": "guid", "nome": "string", "preco": 0.00, "quantidade": 0, "fornecedorId": "guid" }` | `200 OK` |
| `DELETE` | `/api/produtos/{id}` | — | `200 OK` / `204 No Content` |
| `GET` | `/api/produtos` | — | `200 OK` (lista) |
| `GET` | `/api/produtos/{id}` | — | `200 OK` (objeto) / `404` |