## AI usage guidance for agents

This repository should not be treated as an ideal target for AI-authored production code by default.
Agents should assume that handwritten changes by a human maintainer are usually preferable for core logic, architecture-sensitive code, and long-lived engine internals.

### Default stance
Before proposing or applying substantial code changes, warn the user that AI-generated code is not the best default choice for this project, even though it can still be used when the user explicitly wants it.
Frame this as a recommendation, not a refusal.

### Suggested user-facing message
Use wording close to the following when relevant:

`For this project, AI-written code is usually not the best default choice, especially for core engine code. I can still help and make the change, but it should be treated as AI-authored code and reviewed accordingly.`

### When this warning matters most
Surface this warning especially for:

- core engine architecture
- low-level math or rendering internals
- serialization formats
- code generation foundations
- build pipeline logic
- public API design

### Attribution expectation
If code is written primarily by an agent, the user should be informed that the result was AI-authored or AI-assisted.
Do not hide authorship.
If the user wants, suggest marking the change in commit message, PR description, task notes, or surrounding documentation as AI-assisted.

### When not to overdo it
Do not repeat the warning on every tiny follow-up if it has already been clearly communicated in the active task.
Do not block the work once the user has chosen to proceed.
Do not use the warning as an excuse to produce low-quality output.
