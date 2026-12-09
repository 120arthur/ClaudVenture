# Project guide

Projeto Unity. Confira a versão do Editor em `ProjectSettings/ProjectVersion.txt` e os pacotes em `Packages/manifest.json`.

## Ferramentas

- O servidor MCP do Unity está em `.mcp.json` (`unity mcp --project-path .`). Prefira as ferramentas `mcp__unity__*` para editar cena, prefabs, componentes, rodar testes e ler o console. Depois de criar ou editar scripts, confira o estado do Editor (`editor_status`) e o console (`console_get`).
- Ao mexer em `Packages/manifest.json`, use `package_add` / `package_remove` do MCP em vez de editar o JSON à mão.

## Estrutura do repositório

- `Assets/`, `Packages/`, `ProjectSettings/`: projeto Unity.
- `Library/`, `Logs/`, `Temp/`, `UserSettings/`: gerados pelo Unity; não editar nem ler para entender o código.
- `Documentation/`: documentação do projeto (arquitetura, WIP, arquivo morto), fora de `Assets/`. Criada sob demanda.
- `.claude/rules/`: regras sempre ativas. `code-standards.md` (valendo para `*.cs`) e `documentation.md`.
- `.claude/skills/`: fluxos de trabalho e referências.

## Fluxo de trabalho

Para features grandes, use as skills nesta ordem: `research-codebase` → `clarify-requirements` → `create-plan` → `implement-plan` → `project-code-review` → `learn`. Correções pequenas e bem definidas dispensam esse fluxo.

Skills de apoio: `keep-it-simple`, `reason-deeply` e `folder-architecture`. Para ver todas as skills e quando usar cada uma, use `skills-help`.

## Sempre ativo

@.claude/skills/think-independently/SKILL.md
