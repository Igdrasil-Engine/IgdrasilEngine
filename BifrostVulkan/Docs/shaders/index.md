---
title: Vulkan Shader Compilation
order: 1
category: Architecture
tags: [bifrost, vulkan, shaders, slang, rune]
related-api:
  - VulkanShaderCompilerLibraryFactory
  - VulkanSlangShaderCompiler
  - VulkanRuneShaderCompiler
---

# Vulkan Shader Compilation

В `BifrostVulkan` shader compilation теперь оформлен как implementation-specific слой, а не как псевдо-универсальная обертка.

## Что зарегистрировано

`VulkanShaderCompilerLibraryFactory` создаёт библиотеку compiler-ов без создания
Vulkan instance, устройства или окна.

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

По умолчанию `RuneSemanticToSlangLowerer` преобразует определения Rune и генерирует
декларации свойств/привязок. Для исходника отдельной стадии сохранён fallback
`RunePassthroughToSlangLowerer`.

## Пример

```csharp
var library = VulkanShaderCompilerLibraryFactory.CreateDefault();

var target = new ShaderCompilationTarget(
    "Vulkan",
    ShaderArtifactFormat.SpirV,
    VulkanShaderCompilationProfiles.SpirV);

var stage = new ShaderStageDefinition(
    ShaderType.FragmentShader,
    ShaderSourceLanguage.Slang,
    "main",
    sourcePath: "Shaders/Lit.slang",
    code: null);

var result = library.Compile(new ShaderCompilationRequest(target, stage, "Lit.Fragment"));
```

## Следующие шаги

1. Встроить compilation requests в resource pipeline или asset pipeline.
2. Добавить cache metadata: source hash, target profile, compiler version.
3. Развивать семантическое lowering Rune независимо от native рендера.
