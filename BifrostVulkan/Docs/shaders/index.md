---
title: Vulkan Shader Compilation
order: 1
category: Architecture
tags: [bifrost, vulkan, shaders, slang, rune]
related-api:
  - VulkanRenderBackend
  - VulkanShaderCompilerLibraryFactory
  - VulkanSlangShaderCompiler
  - VulkanRuneShaderCompiler
---

# Vulkan Shader Compilation

В `BifrostVulkan` shader compilation теперь оформлен как implementation-specific слой, а не как псевдо-универсальная обертка.

## Что зарегистрировано

`VulkanRenderBackend` отдает `ShaderCompilers`, собранный через `VulkanShaderCompilerLibraryFactory`.

Сейчас в библиотеке два compiler-а:

- `VulkanSlangShaderCompiler`
- `VulkanRuneShaderCompiler`

## Роли compiler-ов

### Slang

`VulkanSlangShaderCompiler` предназначен для прямого пути:

- `Slang source`
- `slangc`
- `SPIR-V`

Он вызывает внешний `slangc`, поэтому сам backend не тащит внутрь себя hardcoded compiler pipeline.

### Rune

`VulkanRuneShaderCompiler` теперь работает как orchestration layer:

- `Rune source`
- `IRuneToSlangLowerer`
- `Slang source`
- `VulkanSlangShaderCompiler`
- `SPIR-V`

Сейчас lowering реализован через `RunePassthroughToSlangLowerer`, то есть временно ожидает Slang-совместимый текст. Это дает уже правильную архитектуру цепочки, но еще не означает, что собственный синтаксис `Rune` полностью готов.

## Пример

```csharp
var backend = new VulkanRenderBackend();

var target = new ShaderCompilationTarget(
    backend.Name,
    ShaderArtifactFormat.SpirV,
    VulkanShaderCompilationProfiles.SpirV);

var stage = new ShaderStageDefinition(
    ShaderType.FragmentShader,
    ShaderSourceLanguage.Slang,
    "main",
    sourcePath: "Shaders/Lit.slang",
    code: null);

var result = backend.ShaderCompilers.Compile(new ShaderCompilationRequest(target, stage, "Lit.Fragment"));
```

## Следующие шаги

1. Встроить compilation requests в resource pipeline или asset pipeline.
2. Добавить cache metadata: source hash, target profile, compiler version.
3. Заменить passthrough lowering на реальный `Rune -> Slang` compiler, вероятно через промежуточный IR или генерацию Slang.
