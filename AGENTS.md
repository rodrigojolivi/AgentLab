# Guia de agentes do Olivitec.AgentLab

O Olivitec.AgentLab é um laboratório de desenvolvimento com agentes de IA. A primeira aplicação planejada é uma API de tarefas em .NET 10.

## Regras do repositório

- Escreva a documentação em português e o código em inglês.
- Use uma branch por feature, com base em `main`. Faça os commits na branch da feature e siga Conventional Commits.
- Mantenha a solução simples e dentro do escopo aprovado.
- Delegue a validação de QA e a revisão a agentes distintos e independentes do Developer.
- Exija aprovação humana antes de fazer merge. Um deploy manual exige autorização explícita.
- Mantenha credenciais fora dos arquivos e dos logs.

## Referências

- [Produto](docs/product.md), [regras de negócio](docs/business-rules.md) e [backlog](docs/backlog.md)
- [Fluxo de trabalho](docs/workflow.md) e [ambiente de desenvolvimento](docs/environment.md)

## Skills do Codex

As instruções de cada papel ficam em `.agents/skills/<papel>/SKILL.md`. Use a skill correspondente à atividade atribuída.

| Skill | Atividade |
| --- | --- |
| [orchestrator](.agents/skills/orchestrator/SKILL.md) | Planejar, delegar e consolidar uma etapa |
| [product-owner](.agents/skills/product-owner/SKILL.md) | Definir produto, regras, backlog e critérios de aceite |
| [tech-lead](.agents/skills/tech-lead/SKILL.md) | Definir a abordagem técnica e coordenar dependências |
| [developer](.agents/skills/developer/SKILL.md) | Implementar a mudança aprovada |
| [qa](.agents/skills/qa/SKILL.md) | Validar os critérios de aceite de forma independente |
| [reviewer](.agents/skills/reviewer/SKILL.md) | Revisar a mudança de forma independente |
| [devops](.agents/skills/devops/SKILL.md) | Validar ambiente, CI e preparação para publicação |
