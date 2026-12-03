# ADR 0001 — Organizar a API de tarefas por operação

**Status** — Aceita. A decisão foi aprovada com o merge do [PR #9](https://github.com/rodrigojolivi/Olivitec.AgentLab/pull/9) para a [issue #8](https://github.com/rodrigojolivi/Olivitec.AgentLab/issues/8).

## Contexto

Antes da refatoração, a Minimal API .NET 10 definia as cinco operações de tarefas e o endpoint de saúde em `Program.cs`. As operações compartilham o mesmo `TaskStore` em memória e usam `TaskItem` como representação de uma tarefa nas respostas que a incluem. À medida que uma operação ganha validações ou contratos próprios, reuni-los com seu endpoint facilita localizar e revisar o comportamento correspondente.

## Alternativas avaliadas

| Alternativa | Benefícios e custos |
| --- | --- |
| Manter a organização atual | Evita movimentação de código e mantém todas as rotas visíveis no mesmo arquivo. A validação e as respostas de cada operação passam a disputar espaço com a configuração da aplicação à medida que os handlers crescem. |
| Organizar por operação no projeto atual | Reúne registro da rota, handler e contratos específicos da operação. Mantém um único projeto de API e o compartilhamento direto dos tipos em memória. A separação depende das pastas e dos namespaces, pois o compilador permite referências entre elas. |
| Separar camadas em projetos | Permite impor fronteiras de dependência pelo compilador e isolar componentes que tenham motivos para evoluir separadamente. Para as cinco operações atuais, acrescenta projetos e referências e pode distribuir uma mudança simples entre várias camadas. |

## Decisão

Organizar cada operação em uma pasta própria dentro de `Olivitec.AgentLab.Api.csproj`. Cada classe de endpoint registra sua rota e contém o handler. O cadastro também mantém localmente `CreateTaskRequest`, usado apenas por essa operação.

| Pasta em `src/Olivitec.AgentLab.Api/` | Responsabilidade |
| --- | --- |
| `Features/Tasks/Create` | `CreateTaskEndpoint` e `CreateTaskRequest` para `POST /tasks`. |
| `Features/Tasks/List` | `ListTasksEndpoint` para `GET /tasks`. |
| `Features/Tasks/GetById` | `GetTaskByIdEndpoint` para `GET /tasks/{id:long}`. |
| `Features/Tasks/Complete` | `CompleteTaskEndpoint` para `PATCH /tasks/{id:long}/complete`. |
| `Features/Tasks/Delete` | `DeleteTaskEndpoint` para `DELETE /tasks/{id:long}`. |
| `Features/Tasks` | `TaskItem` e `TaskStore`, compartilhados entre as cinco operações. |
| `Features/Health` | `HealthEndpoint` para `GET /health`, independente do armazenamento de tarefas. |

`Program.cs` continua como ponto de composição. Ele cria a aplicação, registra `TaskStore` como singleton, chama explicitamente os métodos de mapeamento de saúde e das cinco operações e executa `app.Run()`. A declaração pública parcial de `Program` mantém a entrada usada por `WebApplicationFactory<Program>`. Cada endpoint depende do armazenamento compartilhado conforme a necessidade da operação.

O projeto atual comporta essa organização. Vale reavaliar projetos separados caso surja uma fronteira que precise ser imposta na compilação ou um componente com necessidade concreta de reutilização independente.

## Contratos e concorrência

| Rota | Comportamento a preservar |
| --- | --- |
| `GET /health` | `200 OK` com `application/json` e `{"status":"ok"}`. |
| `POST /tasks` | `201 Created` com `Location: /tasks/{id}` e corpo com `id`, `title` e `isCompleted: false`. Remove espaços das extremidades do título. Retorna `400 Bad Request` para título ausente, nulo, vazio ou composto só por espaços. Títulos repetidos recebem IDs diferentes. |
| `GET /tasks` | `200 OK` com tarefas pendentes e concluídas em ordem crescente de ID, ou `[]` quando a lista estiver vazia. |
| `GET /tasks/{id:long}` | `200 OK` com a tarefa existente ou `404 Not Found`. |
| `PATCH /tasks/{id:long}/complete` | `200 OK` com `isCompleted: true`, inclusive em chamadas repetidas para uma tarefa existente, ou `404 Not Found`. |
| `DELETE /tasks/{id:long}` | `204 No Content` com corpo vazio para tarefa existente, pendente ou concluída, ou `404 Not Found`. A tarefa excluída deixa de aparecer em consultas e listagens. |

Manter as restrições `{id:long}` no roteamento. O `TaskStore` permanece compartilhado por todas as requisições ao mesmo host da API e começa vazio a cada execução. Manter um único bloqueio para leituras e mutações, incluindo geração e inserção de IDs na mesma seção crítica. Os IDs continuam positivos e ascendentes, inclusive sob cadastros concorrentes e após exclusões. A listagem continua materializando uma cópia ordenada sob o bloqueio, e o `TaskItem` permanece imutável. Concluir e excluir concorrentemente respeita a ordem em que as operações adquirem o bloqueio. Uma conclusão executada após a exclusão retorna `404 Not Found`.

## Validação após aprovação

1. Executar a sequência abaixo na base e após a refatoração. Os testes xUnit usam `WebApplicationFactory<Program>` para validar os contratos HTTP, a visibilidade das mudanças entre operações e IDs distintos sob cadastros simultâneos com o mesmo título.
2. Executar a coleção Postman com Newman usando o processo HTTP iniciado por `tests/postman/run.sh`. Conferir a saúde, o fluxo entre cadastro, consulta, conclusão e exclusão, a ordenação, os títulos inválidos e as respostas para IDs inexistentes. O script usa `GET /health` para aguardar a inicialização da API.
3. Conferir no GitHub Actions a passagem dos testes xUnit e da coleção existente no Pull Request da futura refatoração. Usar os contratos da tabela e o diff para verificar que o movimento do código preservou as rotas e a semântica do armazenamento.

```bash
dotnet restore Olivitec.AgentLab.slnx
dotnet build Olivitec.AgentLab.slnx --configuration Release --no-restore
dotnet test Olivitec.AgentLab.slnx --configuration Release --no-build
bash tests/postman/run.sh
```

Os contratos de tarefas estão descritos no [backlog](../backlog.md) e nas [regras de negócio](../business-rules.md). A implementação segue o [fluxo de desenvolvimento](../workflow.md).
