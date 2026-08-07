## IgdrasilProjectTests guidance for agents

When a change needs automated coverage, prefer adding tests to `IgdrasilProjectTests` first.
This project is already the central integration-style and cross-module NUnit test host for the engine.

### Where tests should go
Default location: `IgdrasilProjectTests/Tests/Unit`.
If the feature belongs to an existing sub-area such as math, visual testing, scripting, or packing, place the test next to related files in that subtree.
Prefer adding to an existing test file when the behavior is part of the same unit or scenario; otherwise create a new focused `*Tests.cs` file.

### Why prefer this project
`IgdrasilProjectTests.csproj` already references the major engine modules and includes shared test assets.
It is the right default place when the behavior crosses project boundaries, needs real engine types, or depends on test assets from `Assets/` or `TestData/`.

### Test style
Use NUnit attributes such as `[TestFixture]`, `[Test]`, `[TearDown]`, and targeted attributes like `[Apartment(ApartmentState.STA)]` only when required by the runtime.
Prefer readable tests with explicit setup and direct `Assert.That(...)` assertions.
Use `Assert.EnterMultipleScope()` when checking several related outcomes from one scenario.
Keep helper methods local and small, as in the existing visual-testing tests.

### Naming
Prefer descriptive method names that read like behavior statements, for example `MaterialInitializeFromShaderDefinitionUsesDefaults`.
Use `*Tests` class names matching the unit or subsystem under test.

### Assets and fixtures
Reuse `IgdrasilProjectTests/Assets` and `IgdrasilProjectTests/TestData` instead of inventing ad hoc absolute external paths.
If a new asset is required for a test, place it under one of those folders and make sure the `.csproj` copies it to output when needed.
Avoid adding heavyweight binary fixtures unless they are genuinely necessary to reproduce engine behavior.

### Scope discipline
Prefer testing observable behavior, serialization round-trips, generated outputs, or render/test helpers over private implementation details.
If a change only touches one library and can be verified with a small focused test here, do that instead of building a new test project.
Only create or use a different test project when the repository already has a stronger local convention for that exact subsystem.

### What to avoid
Do not put new production diagnostics, sample code, or manual experiments into `IgdrasilProjectTests`.
Do not leave `[Ignore("Manual test")]` tests behind unless the task explicitly calls for a manual-only scenario.
Do not rely on machine-specific absolute paths in new tests.
