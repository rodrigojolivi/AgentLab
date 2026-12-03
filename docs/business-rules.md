# Regras de negócio

## Entidade `TaskItem`

| Campo | Tipo | Regra |
|---|---|---|
| `id` | Inteiro positivo | Gerado pela API e único durante a execução do processo. |
| `title` | Texto | Obrigatório. A API remove os espaços nas extremidades e permite títulos repetidos. |
| `isCompleted` | Booleano | Começa como `false` e passa a `true` quando a tarefa é concluída. |

## Comportamento

- O cadastro recebe apenas `title`. Um título ausente, vazio ou composto só por espaços é inválido.
- A listagem inclui as tarefas pendentes e concluídas, em ordem crescente de ID.
- A consulta, a conclusão e a exclusão identificam a tarefa pelo ID.
- Repetir a conclusão de uma tarefa mantém o estado concluído.
- A exclusão remove a tarefa da lista, esteja ela pendente ou concluída.
- A lista é compartilhada, fica em memória e começa vazia a cada execução do processo.

O [backlog](backlog.md) descreve as respostas HTTP esperadas.
