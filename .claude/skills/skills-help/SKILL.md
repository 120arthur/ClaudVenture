---
name: skills-help
description: Lists every skill in this project and what each one is for. Use when the user asks which skills exist, what they can do, how to use them, which one to use for a task, or says "help", "ajuda", "quais skills", "o que você sabe fazer neste projeto".
---

# Skills Help

Show the user every skill available in this project and what each is for.

## Process

1. Read the frontmatter (`name` and `description`) of every `.claude/skills/*/SKILL.md`. Do not rely on memory: the list changes as skills are added or removed.
2. Present the skills grouped by purpose, in a table with three columns: **Skill**, **What it does**, **When to use it**. Use these groups, skipping any that are empty, and put any skill that fits none under **Other**:
   - **Workflow:** skills that move a feature forward (clarify, research, plan, implement, review, learn)
   - **Reasoning:** skills that change how Claude thinks or answers
   - **Reference:** skills that hold project conventions (e.g. folder layout)
3. Take "what it does" and "when to use it" from each description, shortened to one line each. Mention the invocation by name (`/skill-name`) and that most also trigger automatically from the request.
4. Also list the always-on rules in `.claude/rules/` (name and one-line purpose), noting they apply automatically and are not invoked.
5. End with the recommended order for a large feature, built from the workflow skills that exist, and note that small, well-defined fixes can skip it.
6. If the user described a task, recommend which skill fits it instead of listing all of them.
