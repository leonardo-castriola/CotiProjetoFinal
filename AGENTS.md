# AGENTS.md — Diretrizes do Repositório

## Regras de Implementação
- **Idioma:** Nomes de entidades, classes, métodos, pastas e comentários de domínio em **português** (`Fornecedor`, `Produto`, `FornecedorId`, etc.).
- **Estilo:** Seguir DDD com as camadas `API`, `Application`, `Domain`, `Infrastructure`, `Blazor` e `Tests`.
- **Execução manual:** Não gerar projetos ou scaffolding automáticos sem explicitar cada arquivo e comando necessário.
- **Ordem de execução:** Respeitar a sequência definida em `06-plano-implementacao.md` e atualizar `07-tarefas.md` conforme cada etapa for concluída.
- **Diagnóstico:** Registrar qualquer falha de migration, Docker, CORS ou mensageria em `09-diagnostico.md`.