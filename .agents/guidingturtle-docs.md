## GuidingTurtle documentation guidance for agents

When writing or editing documentation intended for GuidingTurtle, assume the source of truth is a combination of Markdown content files and XML documentation in code.

### Content structure
Prefer placing docs under a `Docs/` tree with section folders that each contain an `index.md`.
Use `index.md` for landing pages and section overviews.
Do not create orphan folders without an `index.md`.

### Frontmatter
Markdown pages should normally begin with YAML frontmatter.
At minimum, include `title`.
Use `order` on pages where navigation order matters.
Add `category`, `tags`, and `related-api` when they improve discoverability or cross-linking.

Typical shape:

```yaml
---
title: Page Title
order: 1
category: Guides
tags: [setup, api]
related-api:
  - SomeType
---
```

### Writing style
Prefer short, task-oriented pages with clear headings and runnable examples.
Use relative links between docs sections.
Keep one topic per page; split long mixed-topic pages into section folders when needed.
Use fenced code blocks with language tags such as `csharp`, `yaml`, `bash`, or `markdown`.

### Relationship to code docs
For public APIs, keep XML comments in code aligned with the Markdown guides.
When you introduce new public surface area that should appear in docs, add or update XML comments with at least `<summary>`, plus `<param>`, `<returns>`, and `<exception>` where relevant.
Use Markdown docs for tutorials, workflows, architecture, and configuration guidance; use XML comments for API reference material.

### Cross-linking
Use `related-api` in frontmatter when a page explains specific engine types or services.
Prefer relative section links like `../configuration/` or `./advanced-setup/` instead of absolute site paths.
When a page depends on another guide, link it explicitly near the end in a “what next” or related section.

### Practical conventions from this repo
`GuidingTurtle/Docs` already uses hierarchical folders such as `getting-started`, `configuration`, `architecture`, and `writing-docs`.
Match that structure instead of creating flat piles of Markdown files.
If a new topic is large enough to deserve navigation presence, create a folder with its own `index.md` rather than a single loose file.

### What to avoid
Do not treat generated HTML as the editable source; edit Markdown or code comments instead.
Do not leave pages without frontmatter unless the surrounding section already proves that omission is intentional.
Do not use absolute local filesystem paths inside docs links.
