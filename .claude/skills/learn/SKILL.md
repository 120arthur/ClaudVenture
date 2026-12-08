---
name: learn
description: Study a system in the codebase and/or update the project's knowledge bases (Documentation/, .claude/rules/ and .claude/skills/) with what was discovered or changed. Use when the user asks to study, learn about, understand or explain a system, or to capture what was learned after implementing something or at the end of a PR. Trigger phrases include "learn", "study", "estude", "entenda", "aprenda sobre", "me explica como funciona", "quero entender", "update the docs", "atualize a documentação".
---

# Learn

Study a system, then capture what was learned in the project's knowledge bases:

- Documentation (`Documentation/` at the Unity project root)
- Rules (`.claude/rules/`)
- Skills (`.claude/skills/`)

**CRITICAL: After presenting your proposals, you MUST explicitly ask the user for thorough review:**

```
⚠️ IMPORTANT: Please thoroughly review these proposed changes.

Mistakes in skills can compound into future implementation runs.
Please verify:
- Technical accuracy of all claims
- No contradictions with existing skills or documentation
- Links and references are correct

Once you've reviewed and approved, I'll proceed with the updates.
```

## Process

### 1. Research (when the user asked to study or understand a system)

Skip this step if the work is already done in this conversation.

1. Find all relevant source files (scripts, prefabs, ScriptableObjects)
2. Read and understand the code: classes, their responsibilities, and how they interact
3. Trace data flow and event connections
4. Note any non-obvious patterns, hacks, or design decisions

### 2. Gather What Changed

Use the best source available:

- **Work was done or studied in this conversation:** use the conversation as the source. It holds the reasoning behind decisions, which the diff does not.
- **Fresh context (end of PR, or the work was done elsewhere):** get the branch diff against main and read it.

```powershell
git diff main...HEAD -- Assets
```

When both are available, use the conversation for intent and the diff to catch anything the conversation missed.

### 3. Identify What Is Worth Capturing

- New systems or subsystems not covered by existing documentation
- Patterns or conventions that don't exist in `.claude/rules/` or `.claude/skills/` yet
- Existing docs or skills that are now outdated or inaccurate
- New workflows that would benefit from a skill in `.claude/skills/`
- Systems complex enough to warrant a doc in `Documentation/`

### 4. Examine Existing Knowledge Bases

Review all files in `Documentation/`, `.claude/rules/` and `.claude/skills/`, not just the ones touched. There may be related entries you are unaware of.

### 5. Propose Updates

For each knowledge base, create a structured proposal:

**Documentation (`Documentation/`)**
- [NEW/UPDATE/REMOVE] `path/to/doc.md` — description of change

**Rules (`.claude/rules/`)**
- [NEW/UPDATE/REMOVE] `path/to/rule.md` — description of change

**Skills (`.claude/skills/`)**
- [NEW/UPDATE/REMOVE] `path/to/SKILL.md` — description of change

### 6. Present Proposals and Wait for Approval

Present all proposals, then explicitly ask the user to review before proceeding.

### 7. Execute Approved Updates

After developer approval, apply the approved changes.

## Guidelines

1. **Keep docs and skills high-level** — describe patterns and intent, not implementation details. For implementation details, link to the relevant source files.
2. **Only propose, never edit** — during the review phase, only create proposals. Execute edits only after explicit approval.
3. **No threshold for updates** — updating existing docs or skills requires no minimum size.
4. **Threshold for NEW docs** — only create a new `Documentation/` entry when the system is complex enough that an AI would struggle to understand it from reading the code alone. See `.claude/rules/documentation.md`.
