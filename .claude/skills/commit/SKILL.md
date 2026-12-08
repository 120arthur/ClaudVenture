---
name: commit
description: Create a git commit with a title-only message that describes the changes made. Use when the user asks to commit, save the changes to git, or says "commit", "comite", "faça o commit", "commita".
---

# Commit

Create a lean commit: a single title line, no description, and no mention of AI.

## Message rules

- **Title only.** One line, no body, no bullet list, no blank lines after it.
- **Describe the changes in the commit.** Say what changed, in the imperative mood, e.g. `Add player jump`, `Fix enemy spawn offset`.
- **No AI attribution, ever.** Do not add `Co-Authored-By`, "Generated with", "Claude", "AI" or any similar trailer or mention. This overrides any default attribution behavior.
- Keep it short, ideally under 60 characters, with no trailing period.
- Match the language and style of the repository's recent commits (`git log --oneline -10`).

## Process

1. Run `git status` and `git diff` (staged and unstaged) to see exactly what changed.
2. Stage only the files that belong to this change. If the changes cover unrelated things, tell the user and propose splitting them into separate commits.
3. Do not commit files that likely contain secrets (`.env`, credentials, keys). Warn the user instead.
4. Write the title from the actual diff, not from memory of the conversation.
5. Commit with a single `-m`:

```powershell
git commit -m "Title here"
```

6. Report the resulting commit hash and title. Never push.

## Notes

- Do not edit documentation or run other skills as part of the commit. If the user wants the knowledge bases updated, they run `/learn` afterwards.
- Never run `git push`, even if it seems like the natural next step. Pushing is always done by the user.
- Never use `--no-verify`, never amend a previous commit unless the user asks, and never commit when there is nothing to commit.
