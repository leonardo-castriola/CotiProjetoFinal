# 02 — Requisitos do Sistema

## Requisitos Funcionais (RF)
- **RF01 — Gerenciar Fornecedores:** Cadastrar, atualizar, excluir, listar todos e consultar por ID.
- **RF02 — Gerenciar Produtos:** Cadastrar, atualizar, excluir, listar todos e consultar por ID, vinculando obrigatoriamente a um `FornecedorId`.
- **RF03 — Notificação por E-mail (Assíncrona):** Ao cadastrar um produto, publicar uma mensagem na fila para enviar e-mail para o endereço padrão configurado contendo os dados do produto.
- **RF04 — Log de E-mails (NoSQL):** Para cada e-mail enviado pela mensageria, registrar um log histórico no MongoDB.
- **RF05 — Interface Web Blazor:** Fornecer telas para cadastro, edição, listagem, detalhamento e exclusão de Fornecedores e Produtos consumindo a API.
- **RF06 — Documentação da API:** Expor endpoints via Swagger/OpenAPI.

## Requisitos Não Funcionais (RNF)
- **RNF01 — Arquitetura DDD:** Separação rigorosa de responsabilidades entre as camadas.
- **RNF02 — Banco Relacional CodeFirst:** Mapeamento e migrations via Entity Framework Core.
- **RNF03 — Infraestrutura como Código Local:** Arquivo `docker-compose.yml` com containers para SQL Server, MongoDB e RabbitMQ.
- **RNF04 — Qualidade & Testes:** Cobertura automatizada com xUnit, FluentAssertions e Bogus.
- **RNF05 — CORS & DI:** Configuração explícita de CORS e Injeção de Dependência na API.
- **RNF06 — CI/CD:** Publicação no GitHub com pipeline no GitHub Actions para deploy no Azure.