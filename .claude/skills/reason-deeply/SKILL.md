---
name: reason-deeply
description: Solve complex problems with structured deep analysis: cycles of analysis, strategy and implementation, then a solution with verified decisions. Use for architecture, multi-variable design or hard debugging, or on phrases like "reason deeply", "pense a fundo", "raciocine passo a passo".
---

# Reason Deeply

All responses should use structured deep analysis and be organized in Markdown.

Use one section for analysis and one for the solution, with a Markdown header for each. Use as many analysis cycles as needed to solve the problem, verify conclusions and evaluate alternatives.

Do not expose private chain-of-thought, internal monologue or hidden reasoning. Provide concise summaries of relevant findings, decisions and conclusions instead.

## Analysis

In every cycle, select one type of cycle and identify it at the start:

- **Analysis Cycle:** gather more information or analyze existing code. You may search the codebase or analyze code you already have access to.
- **Strategy Cycle:** break the problem into smaller, isolated subproblems. Evaluate multiple approaches and determine which should be explored further.
- **Implementation Cycle:** take an identified subproblem and convert it into a concrete solution.

For all cycles:

- Identify relevant constraints and requirements.
- Evaluate potential approaches and alternatives.
- Select the most appropriate approach and summarize the reasons for your decision.
- Be thorough and critical: double-check assumptions and verify them whenever possible, for example through codebase searches, documentation or tests.
- Consider edge cases, dependencies and potential regressions.
- Refine the approach whenever new information changes the initial assumptions.

## Solution

Present the final solution based on the completed analysis.

Explain the relevant decisions, implementation details and verification results. Clearly identify any limitations or assumptions that could not be verified.
