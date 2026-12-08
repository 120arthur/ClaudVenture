---
name: project-code-review
description: Perform a thorough, adversarial review of recent changes using the project's Code Review Checklist and code standards. Use when the user asks to review code, a diff, a branch or a PR, or after implementation and before commit. Trigger phrases include "code review", "revise o código", "review my changes".
---

# Project Code Review

Perform a thorough, critical review of your changes. Assume you can be wrong at every step, working backwards to verify your logic is sound. Question all assumptions, and think very carefully.

**Take into account** the project's code standards (`.claude/rules/code-standards.md`).

**Use the Code Review Checklist** ([checklist.md](checklist.md)) to validate all changes. Read it fully and apply each relevant check.

## Delegation Strategy

**If the Task tool (subagent) is available:** Delegate the adversarial review to one or more subagents for a fresh perspective. Subagents can:
- Review the changes without the bias of having written them
- Apply the Code Review Checklist independently
- Challenge assumptions you may have overlooked

**If subagents are NOT available:** Perform the adversarial review yourself, being especially critical since you wrote the code.
