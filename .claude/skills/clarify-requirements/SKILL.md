---
name: clarify-requirements
description: Clarify requirements before writing code. Use before implementing a large feature or significant change (new system, multi-area change, architectural or pattern-level change, vague scope), and before /create-plan. Trigger phrases include "nova feature", "new feature", "mudança grande", "big change", "implementar sistema", "refatorar", "adicionar", "criar sistema", "feature grande", "major change", "architectural change", "clarify requirements", "esclarecer requisitos".
---

# Clarify Requirements

Before writing any code, fully understand the requirements. Do not start implementing until ambiguous aspects are resolved.

## When This Applies

Treat the request as large when any of these are true:

- New system or subsystem from scratch
- Touches multiple areas of the codebase (e.g. gameplay + UI + save data)
- Architectural or pattern-level change
- Scope is vague or has many open questions
- User explicitly says "feature grande", "mudança grande", "major change", etc.

For small, well-defined fixes (single bug, one-line change, clear scope), skip this skill and implement directly.

## Process

### 1. Research First (If Needed)

If the request involves existing systems you have not explored in this session, run `/research-codebase` before asking questions. Ground your questions in what actually exists in the codebase.

### 2. Ask Clarifying Questions

Cover at minimum:

1. Expected inputs and outputs
2. Edge cases and error handling
3. Performance requirements
4. Integration points with existing systems
5. Required validation and constraints
6. Success criteria and acceptance tests

Ask focused questions. Do not dump all questions at once; work in rounds if the scope is large.

### 3. Confirm Understanding

For complex requirements, restate your understanding and wait for confirmation before proceeding.

### 4. Next Step

Once requirements are clear:

- **Large feature** → suggest `/create-plan`
- **Small but now clear** → proceed with minimal implementation
