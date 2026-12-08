# Documentation

Project documentation is English only. It lives in `Documentation/` at the Unity project root (the folder that contains `Assets/`), **never** under `Assets/`.

## Where docs live

| Location | Use for |
|----------|---------|
| `Documentation/Architecture/` | Maintained high-level design that stays true as code evolves |
| `Documentation/WIP/[feature]/research/` | Temporary codebase research snapshots |
| `Documentation/WIP/[feature]/plans/` | Implementation plans |
| `Documentation/WIP/[feature]/notes/` | Scratch notes |
| `Documentation/Archive/` | Retired material (not maintained) |

Create these folders on demand; do not keep empty skeletons. Process knowledge (how to work) belongs in `.claude/skills/` and `.claude/rules/`, not in `Documentation/`.

## Create vs update

- **Update** an existing doc when the truth changed.
- **Create** a new Architecture doc only when a system is complex enough that an AI or new teammate would struggle to understand it from the code alone.
- Prefer one source of truth. Do not duplicate the same design in Architecture and in a long-lived WIP note.
- Verify docs against the code before trusting them, and fix or delete the ones that disagree.
- Keep maintained Architecture docs high-level: no stale line numbers or implementation dumps. Line maps belong in short-lived research.

## Lifecycle

WIP research → WIP plan → feature ships → promote durable design to `Architecture/` (process-only knowledge goes to a skill or rule) and delete or archive the obsolete WIP so links do not rot → run the `learn` skill.
