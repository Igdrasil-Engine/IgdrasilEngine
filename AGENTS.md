# Agent Instructions

The shared source of truth for agent guidance in this repository is the `.agents/` directory.

Before making changes, review the relevant files in `.agents/`, especially:

- `ai-usage.md`
- `coding-style.md`
- `igdrasil-project-tests.md`
- `guidingturtle-docs.md`
- `sapphirecodegen-templates.md`

Tool-specific instruction files may exist in directories such as `.codex/`, `.cursor/`, `.windsurf/`, or `.github/`, but they should be treated as pointers back to `.agents/`.

If any other instruction file conflicts with `.agents/`, follow `.agents/`.
