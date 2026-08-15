---
title: Shader System
order: 1
category: Architecture
tags: [bifrost, shaders, compilation, rune]
related-api:
  - IRenderBackend
  - IShaderCompiler
  - ShaderCompilerLibrary
  - ShaderStageDefinition
---

# Shader System

`Bifrost` теперь отделяет декларацию шейдера от его компиляции под конкретный backend.

## Идея

- `ShaderStageDefinition` хранит stage, язык (`Rune`, `Slang`, `Glsl`), entry point и источник.
- `IRenderBackend` публикует `ShaderCompilers`, то есть набор compiler-ов именно этого backend-а.
- `ShaderCompilerLibrary` выбирает лучший compiler по `CanCompile(...)` и `Priority`.

Это позволяет не делать вид, что все backend-ы одинаковые:

- `Vulkan` может иметь собственные compiler-ы, например `Rune -> Slang -> SPIR-V`.
- будущий `Bifrost OpenGL` сможет зарегистрировать только свои compiler-ы, например `Rune -> GLSL`.
- особые кейсы можно закрывать добавлением еще одного compiler-а, не ломая общий shader API.

## Базовый поток

```csharp
var target = new ShaderCompilationTarget(
    backendName: backend.Name,
    preferredFormat: ShaderArtifactFormat.SpirV,
    profile: "sm_6_5");

var stage = new ShaderStageDefinition(
    ShaderType.VertexShader,
    ShaderSourceLanguage.Slang,
    "main",
    sourcePath: "Shaders/Triangle.slang",
    code: null);

var request = new ShaderCompilationRequest(target, stage, "Triangle.Vertex");
var result = backend.ShaderCompilers.Compile(request);
```

## Текущий статус

- В `Bifrost` готов общий каркас registry/request/result.
- В `BifrostVulkan` добавлены implementation-specific compiler-ы:
  - `VulkanSlangShaderCompiler`
  - `VulkanRuneShaderCompiler`
- `VulkanRuneShaderCompiler` теперь строит цепочку `Rune -> Slang -> SPIR-V`.
- Текущий lowering из `Rune` пока passthrough, то есть ожидает Slang-совместимый текст и лишь резервирует правильную архитектурную точку для будущего настоящего DSL-компилятора.

## Что дальше

1. Подключить compilation step в будущий render pipeline или resource pipeline.
2. Добавить cache key по stage source + target profile + compiler version.
3. Заменить passthrough lowering на настоящий `Rune` compiler и добавить отдельный путь для `OpenGL`.
