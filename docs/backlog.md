# Backlog

Cada feature corresponde a uma operação da API. Os critérios abaixo usam os campos e os estados definidos nas [regras de negócio](business-rules.md).

## 1. Cadastrar tarefa

`POST /tasks`

- Um título válido retorna `201 Created`, a representação da tarefa com `isCompleted: false` e um cabeçalho `Location` apontando para `/tasks/{id}`.
- Se o título tiver espaços nas extremidades, a tarefa retornada contém o título sem esses espaços.
- Um título ausente, vazio ou composto só por espaços retorna `400 Bad Request`.
- Dois cadastros com o mesmo título recebem IDs distintos.

## 2. Listar tarefas

`GET /tasks`

- Retorna `200 OK` com todas as tarefas em ordem crescente de ID.
- Sem tarefas cadastradas, retorna `200 OK` com `[]`.

## 3. Consultar tarefa por ID

`GET /tasks/{id}`

- Um ID existente retorna `200 OK` com a tarefa correspondente.
- Um ID inexistente retorna `404 Not Found`.

## 4. Concluir tarefa

`PATCH /tasks/{id}/complete`

- Um ID existente retorna `200 OK` com a tarefa e `isCompleted: true`.
- Repetir a operação retorna `200 OK` com a mesma tarefa concluída.
- Um ID inexistente retorna `404 Not Found`.

## 5. Excluir tarefa

`DELETE /tasks/{id}`

- Uma tarefa existente, pendente ou concluída, é removida e a API retorna `204 No Content`.
- Após a exclusão, a tarefa deixa de aparecer na listagem. Consultar ou excluir o mesmo ID retorna `404 Not Found`.
