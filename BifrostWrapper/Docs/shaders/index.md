---
title: Shader System
order: 1
category: Architecture
tags: [bifrost, shaders, compilation, rune]
related-api:
  - IShaderCompiler
  - ShaderCompilerLibrary
  - ShaderStageDefinition
---

# Shader System

`Bifrost` теперь отделяет декларацию шейдера от его компиляции под конкретный backend.

## Идея

- `ShaderStageDefinition` хранит stage, язык (`Rune`, `Slang`, `Glsl`), entry point и источник.
- `IShaderCompilerLibrary` хранит набор compiler-ов выбранной цели независимо от окна и устройства.
- `ShaderCompilerLibrary` выбирает лучший compiler по `CanCompile(...)` и `Priority`.

Это позволяет не делать вид, что все backend-ы одинаковые:

- `Vulkan` может иметь собственные compiler-ы, например `Rune -> Slang -> SPIR-V`.
- будущий `Bifrost OpenGL` сможет зарегистрировать только свои compiler-ы, например `Rune -> GLSL`.
- особые кейсы можно закрывать добавлением еще одного compiler-а, не ломая общий shader API.

## Базовый поток

```csharp
var target = new ShaderCompilationTarget(
    backendName: "Vulkan",
    preferredFormat: ShaderArtifactFormat.SpirV,
    profile: VulkanShaderCompilationProfiles.SpirV);

var stage = new ShaderStageDefinition(
    ShaderType.VertexShader,
    ShaderSourceLanguage.Slang,
    "main",
    sourcePath: "Shaders/Triangle.slang",
    code: null);

var request = new ShaderCompilationRequest(target, stage, "Triangle.Vertex");
// Factory находится в IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation.
var library = VulkanShaderCompilerLibraryFactory.CreateDefault();
var result = library.Compile(request);
```

## Текущий статус

- В `Bifrost` готов общий каркас registry/request/result.
- В `BifrostVulkan` добавлены implementation-specific compiler-ы:
  - `VulkanSlangShaderCompiler`
  - `VulkanRuneShaderCompiler`
- `VulkanRuneShaderCompiler` теперь строит цепочку `Rune -> Slang -> SPIR-V`.
- `RuneSemanticToSlangLowerer` генерирует Slang-декларации из Rune properties/bindings;
  `RunePassthroughToSlangLowerer` сохранён как fallback для готового stage source.
- Артефакты vertex/fragment SPIR-V с entry point `main` передаются Forge через
  `ForgeMaterialDescription.FromArtifacts`. Декларации bindings должны соответствовать
  текущему [контракту Forge](../forge/index.md).

## Что дальше

1. Подключить compilation step в будущий render pipeline или resource pipeline.
2. Добавить cache key по stage source + target profile + compiler version.
3. Развивать Rune lowering и новые цели компиляции отдельно от native render runtime.
