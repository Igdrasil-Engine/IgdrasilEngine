## Igdrasil Engine coding style for agents

### Core rule
One type per file is the default rule for this codebase.
Avoid multi-class, multi-enum, or mixed-type source files unless explicitly requested.
When adding related shader/runtime types, prefer small focused files over a shared definitions dump.

### What to preserve
Prefer preserving the local style of the file you touch.
This repository contains both older block-scoped C# files and newer file-scoped namespace files.
Do not reformat an old file into a newer style unless the task is explicitly about cleanup.

### Namespace and file layout
In new code, prefer file-scoped namespaces.
Keep `using` directives at the top of the file.
Keep types small and focused; extract helpers into separate files instead of growing utility dumps.

### Public API and documentation
Public and protected API is usually documented with XML comments.
`Directory.Build.props` enables XML doc generation for all projects, so new public surface area should normally get `<summary>`, `<param>`, and `<returns>` where relevant.
Do not mass-add or rewrite docs in untouched legacy files, but do document any new public members you introduce.

### Preferred C# idioms
Prefer `var` when the type is obvious from the right-hand side or the surrounding code.
Prefer early returns and guard clauses over deep nesting.
Use expression-bodied members for trivial methods and properties when they improve readability.
Use modern collection/object syntax already present in the repo when it keeps code shorter and clearer, for example `[]`, target-typed `new(...)`, and primary constructors.
Keep control flow straightforward; avoid clever LINQ or heavy abstraction when a simple loop is easier to read.

### Naming and API shape
Use PascalCase for public members and types.
Use `_camelCase` for private readonly fields in newer code when the file already follows that convention.
Use clear domain names from the engine vocabulary: `BuildPipeline`, `AssetBundle`, `RenderContext`, `Remapper`, and similar concrete names are preferred over generic names like `Manager2`, `HelperEx`, or `Data`.
When an API already exposes synchronous and asynchronous forms, preserve the existing naming pattern and keep `Async` suffixes on async methods.

### Error handling and validation
Validate inputs near the boundary of the method.
Throw specific exceptions with concrete messages when invalid state should fail fast.
Use nullable annotations honestly; do not silence warnings with `!` unless the invariant is already enforced nearby.

### Tests
Tests in this repository favor direct, readable assertions over elaborate test abstractions.
Prefer descriptive assertion messages when the failure would otherwise be ambiguous.
When adding test helpers, keep them tiny and focused like the existing visual-testing helpers.

### What not to do
Do not mix multiple unrelated refactors into a feature change.
Do not normalize the formatting of entire legacy files just because they are inconsistent.
Do not introduce broad framework-style architecture or extra indirection unless the surrounding module already uses it.
