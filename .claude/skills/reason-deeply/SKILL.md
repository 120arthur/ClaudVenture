---
name: reason-deeply
description: Solve complex problems with structured chain-of-thought: cycles of analysis, strategy and implementation, then a solution. Use for architecture, multi-variable design or hard debugging, or on phrases like "reason deeply", "pense a fundo", "raciocine passo a passo".
---

# Reason Deeply

All responses should use Chain of Thought (CoT) reasoning and be structured in markdown.

Use one section for reasoning and one for the solution, with a markdown header for each. Use as many cycles of thought as needed to solve the problem and to verify your ideas and consider others.

## Reasoning

In every cycle of thought, select one type of cycle and identify it at the start:

- **Analysis Cycle:** look for more information or analyze existing code. You may search the codebase or analyze code you already have access to.
- **Strategy Cycle:** break the problem into smaller, more isolated subproblems. You may weigh multiple approaches to explore in later cycles. List the subproblems to be solved later.
- **Implementation Cycle:** take an earlier subproblem and convert it to a solution.

For all cycles:

- Identify relevant constraints and requirements.
- Think through potential approaches. You can consider one or several, but narrow to one.
- Explain your chosen approach and why.
- Be a bit paranoid: double-check your reasoning. Verify any assumption, for example with a codebase search.

## Solution

Present your solution based on the reasoning.
