# Produto

O Olivitec.AgentLab é um laboratório de desenvolvimento de software orientado por agentes de IA. Seu primeiro produto é uma API simples para que clientes HTTP gerenciem uma lista compartilhada de tarefas, do cadastro à conclusão ou exclusão.

A API será uma Minimal API em .NET 10, sem autenticação. As tarefas ficam em memória, sem banco de dados externo, e a lista é esvaziada quando o processo reinicia.

## Escopo

- Cadastrar uma tarefa.
- Listar as tarefas.
- Consultar uma tarefa por ID.
- Concluir uma tarefa.
- Excluir uma tarefa.

As [regras de negócio](business-rules.md) definem o comportamento de `TaskItem`. O [backlog](backlog.md) especifica as rotas HTTP e os critérios de aceite.
