## SapphireCodegen template guidance for agents

When working with SapphireCodegen, preserve the design philosophy of the generator itself.
The goal is not merely to render text from Scriban, but to encode stable families of source files from a small set of explicit concepts and variations.
`IgdrasilMath` is a strong example of this approach, but the rule applies to all generated domains, not only math.

### Core idea
Think in terms of type families, dimensions, scalar kinds, feature sets, and predictable variations.
A good SapphireCodegen template captures a reusable structure once and expands it into a coherent set of outputs.
Do not treat templates as one-off file macros when the target domain clearly wants a systematic family.

### Source of truth
Before changing a template, inspect the existing generated or adjacent handwritten family in the target module.
Use the local project as the canonical API model.
If a subsystem already has a recognizable ordering of members, naming rules, constructor shapes, helper methods, or file layout, the template should preserve that instead of introducing its own micro-style.

### Data-driven generation
Prefer templates driven by explicit metadata:
component lists,
dimension counts,
type prefixes,
member sets,
conversion relationships,
variant matrices,
and optional features.
Keep these concepts visible in YAML/config or clear template parameters.
Avoid burying core generation logic inside opaque template conditionals when it could be modeled directly as data.

### Family consistency
Generated siblings should feel obviously related.
Keep naming, member order, operator order, documentation shape, and file layout stable across variants.
If one generated family exposes a repeated rhythm, preserve it across all outputs unless the domain genuinely requires divergence.
`IgdrasilMath` is a useful example here because vectors, matrices, boxes, and quaternions are easiest to maintain when each family member follows the same conceptual skeleton.

### Respect intentional asymmetry
Consistency does not mean forcing everything to be identical.
Some families intentionally diverge by scalar type, dimension, runtime role, or serialization behavior.
Model those differences explicitly in the template inputs.
Do not erase real domain differences just to keep the template “clean”.

### Output should be reviewable
Generated code must be deterministic and diff-friendly.
Stable ordering matters.
Avoid config-sensitive reordering, incidental whitespace churn, or template behavior that makes sibling files drift unpredictably.
A reviewer should be able to compare two generated files and immediately understand which variation changed.

### Template responsibility boundaries
Put structural generation rules in templates.
Put domain facts and variations in YAML/config.
Put project-wide defaults in shared parameter files when the same concept applies across many templates.
Do not force every consuming project to restate the same invariant if SapphireCodegen can express it once at the appropriate layer.

### Project integration
SapphireCodegen can consume project context and layered parameters.
Use that capability to make generated code align automatically with the host project instead of hardcoding names or paths in each template.
Folder-level parameters, file-level parameters, variant definitions, and project metadata should cooperate rather than compete.

### Documentation expectations
When the target family uses XML comments or other repeated documentation structure, generate them consistently.
Do not richly document one generated sibling while leaving parallel siblings structurally incomplete without a good reason.
If a template set is non-trivial, document the concepts it expects:
which parameters define the family,
which parameters define a variation,
and what invariants the generated output is meant to preserve.

### IgdrasilMath as an example, not a limit
Use `IgdrasilMath` as a reference for the kind of conceptual compression SapphireCodegen is good at:
many files,
small controlled variations,
shared structure,
predictable relationships between siblings.
Apply the same mindset to other domains whenever a subsystem has repeated architectural patterns.

### What to avoid
Do not design templates as disconnected single-file snippets when the subsystem is clearly family-based.
Do not move core domain structure out of the template system and into manual post-generation edits.
Do not optimize for clever template tricks if they hide the conceptual model of the generated family.
Do not let one generated variant drift into a different API style unless that divergence is an intentional part of the domain.
