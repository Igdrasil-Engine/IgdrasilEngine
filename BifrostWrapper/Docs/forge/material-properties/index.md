---
title: Параметры и текстуры материалов Rune
order: 6
category: Rendering
tags: [forge, rune, materials, uniforms, textures, compute]
related-api:
  - ForgeParameters
  - ForgeParameterizedObject
  - ForgeParameterLayout
  - ForgeRenderPipeline
---

# Параметры и текстуры материалов Rune

`Properties` объявляет типизированные значения, общие для стадий всех Pass одного
шейдера. Каждый материал и compute-программа имеют собственную коллекцию
`Parameters`, созданную с указанными в Rune значениями по умолчанию.

```text
Properties
{
    Float Exposure "Экспозиция" = 1
    Vector4 Tint = (1, 1, 1, 1)
    Matrix4x4 SurfaceTransform = Identity
    Texture2D Albedo = "textures/stone.png"
    Texture2D Detail = "white"
}
```

Обращайтесь к имени непосредственно в Rune-коде Vertex, Fragment или Compute:

```hlsl
float4 color = Albedo.SampleLevel(uv, 0) * Tint * Exposure;
float4 transformed = mul(SurfaceTransform, float4(position, 1));
```

Не объявляйте одноимённые uniforms/samplers вручную: объявления добавляет Rune.
`Texture2D` здесь создаёт combined `Sampler2D`; вызов `SampleLevel(uv, lod)` работает
и в compute, и в vertex, где автоматические fragment derivatives отсутствуют.
Обычная `.Sample(uv)` допустима во Fragment.

## Типы и значения по умолчанию

| Rune | Значение по умолчанию, пример | C# |
| --- | --- | --- |
| `Float` | `1.5` | `SetFloat(name, float)` |
| `Int` | `-1` | `SetInt(name, int)` |
| `UInt` | `4` | `SetUInt(name, uint)` |
| `Bool` | `true` / `false` | `SetBool(name, bool)` |
| `Vector2` / `float2` | `(1, 2)` | `SetVector(name, FVector2)` |
| `Vector3` / `float3` | `(1, 2, 3)` | `SetVector(name, FVector3)` |
| `Vector4` / `float4` / `Color` | `(1, 1, 1, 1)` | `SetVector(name, FVector4)` |
| `Matrix2x2` / `float2x2` | `Identity` или 4 числа | `SetMatrix(name, FMatrix2x2)` |
| `Matrix3x3` / `float3x3` | `Identity` или 9 чисел | `SetMatrix(name, FMatrix3x3)` |
| `Matrix4x4` / `float4x4` / `Matrix` | `Identity` или 16 чисел | `SetMatrix(name, FMatrix4x4)` |
| `Texture2D` / `Sampler2D` / `Texture` | `"white"`, `""` или ID ассета | `SetTexture(name, ForgeTexture?)` |
| `UIntTexture2D` / `Texture2DUint` | `""` или ID integer-ассета; назначение обязательно | `SetTexture(name, ForgeTexture)` |

Числа используют точку как десятичный разделитель. Матрицы перечисляются **по
строкам**, в одних скобках: `(m11, m12, m21, m22)` для 2×2. Транспонировать
IgdrasilMath-матрицы перед `SetMatrix` не требуется. В шейдере используются
обычные математические `floatNxN` и `mul`.

Имена чувствительны к регистру. Неизвестное имя, неверный тип или NaN/Infinity
вызывают исключение. Имена должны быть ASCII-идентификаторами; `main`, префиксы
`Rune` и `_Rune` зарезервированы. `Double`, `String`, массивы и произвольные
структуры в параметрах Forge пока не поддерживаются.

## Материал и compute-программа из C#

```csharp
using var material = context.CreateMaterial(compiler.Compile(shader, "Forward"));
material.SetFloat("Exposure", 1.25f);
material.SetVector("Tint", new FVector4(1, 0.8f, 0.6f, 1));
material.SetMatrix("SurfaceTransform", FMatrix4x4.Identity);
material.SetTexture("Albedo", stoneTexture);

using var program = context.CreateComputeProgram(compiler.CompileCompute(shader, "Generate"));
program.SetFloat("Exposure", 0.7f);
program.SetTexture("Albedo", stoneTexture);
frame.Dispatch(program, storageTarget, groupsX: 160, groupsY: 90);
```

Те же методы доступны через `material.Parameters` и `program.Parameters`.
Старый `material.SetTexture(texture)` назначает фиксированный цветовой вход
binding 1. Именованный `SetTexture("Albedo", texture)` назначает именно Property.
Материал с Properties автоматически получает белый фиксированный вход, если
`SetTexture(texture)` не вызывался.

`Draw`, все `DrawInstanced` и `Dispatch` захватывают текущие числовые значения
и привязки текстур. Изменение параметров после одной команды влияет только на
следующие команды. Материал/программу и исходные handles текстур можно освободить
после постановки команд в очередь: кадр удерживает необходимые ресурсы до fence.
Это снимок **привязок**, а не копия пикселей изменяемой текстуры.

## Загрузка текстур из ассетов

Путь в Property — идентификатор для загрузчика приложения, а не неявное чтение
файла Forge. Передайте resolver существующей системы ассетов:

```csharp
material.LoadTextures(assetId => textureCache.GetOrLoad(assetId));
// Эквивалентно material.Parameters.LoadTextures(...).
```

Resolver возвращает `ForgeTexture` этого же контекста. Коллекция сохраняет свой
handle; владение возвращённым исходным handle остаётся у загрузчика. Если resolver
создаёт временные текстуры, освободите их после `LoadTextures`. Кэш загрузчика
может переиспользовать одну текстуру для нескольких свойств и материалов.

`LoadTextures` обрабатывает только ещё не назначенные свойства с непустым ID,
отличным от `white`. Повторный вызов не перезагружает уже назначенные свойства.
`SetTexture(name, null)` явно выбирает белую текстуру, в том числе вместо пути
из Rune. Попытка рисовать с незагруженным ID выдаёт понятную ошибку с именем
свойства; исправьте её через `SetTexture` или `LoadTextures`.

Для свойства нужен цветовой sampled texture, включая `target.GetColorTexture()`.
`Texture2D` принимает float/normalized форматы, `UIntTexture2D` — unsigned integer
форматы. Для unsigned используйте точный `.Load(int3(pixel, 0))`; null не заменяет
его float-текстурой. См. [integer attachments](../surface-ids/).
Он должен быть заполнен и сохранён более ранним проходом. Нельзя одновременно
читать Property-текстуру и писать в тот же attachment. Depth передаётся через
`InputDepth` / `SetDepthTexture`, а не через цветовой `Texture2D` Property.

## Параметры автоматического pipeline

```csharp
using var pipeline = context.CreateRenderPipeline(shader, compiler);
pipeline.Parameters.LoadTextures(assetId => textureCache.GetOrLoad(assetId));
pipeline.Parameters.SetFloat("Exposure", 1.2f);
pipeline.Parameters.SetVector("Tint", new FVector4(1, 1, 1, 1));

pipeline.Execute(frame, width, height, pass =>
{
    pass.Material.SetFloat("Exposure", 0.8f);
    pass.Frame.Draw(mesh, pass.Material);
});

// Применить общие значения и затем задать override до следующего Execute:
pipeline.ApplyParameters();
pipeline.GetParameters("Generate").SetFloat("Exposure", 0.5f);
```

Изменённые общие `pipeline.Parameters` копируются во **все** проходы в начале
следующего `Execute`, целиком заменяя предыдущие pass overrides. Если общие
параметры не менялись, значения `GetParameters(passName)` сохраняются. Поэтому
после изменения общих значений задавайте scene overrides внутри callback, а
compute/fullscreen overrides — после явного `ApplyParameters`.
Если общие параметры вообще не менялись, pass overrides работают и до первого
Execute. Общие параметры нельзя менять внутри Execute; используйте параметры
конкретного прохода.

## Layout и прекомпиляция

Общий контракт Forge использует set 0:

| Binding | Graphics | Compute |
| --- | --- | --- |
| 0 | Frame/model/view/projection/tint | Storage image `RuneOutput` |
| 1 | Фиксированный color sampler | `RuneColor` |
| 2 | Depth sampler | `RuneDepth` |
| 3 | Numeric Properties uniform buffer | Тот же layout Properties |
| 4–11 | До 8 named Texture2D | Те же именованные samplers |
| 12 | Draw identity UBO: Object/Material ID | Не используется |
| 13 | `RuneIds` для InputIds | `RuneIds` для InputIds |
| 14 | Автоматические RuneProjection/RuneInverseProjection | Матрицы камеры для размеров compute target |

Каждый scalar/vector занимает 16 байт; NxN-матрица занимает N строк по 16 байт.
Лимит числовых значений — 16 KiB, текстур — 8 на shader. Порядок объявления
определяет layout; шейдер и его Properties должны компилироваться вместе.

Существующий `Bindings { Property Exposure -> uExposure }` создаёт alias для
shader-кода, C# продолжает использовать имя `Exposure`. `Engine Projection` и
`Engine InverseProjection` создают aliases автоматических матриц камеры; для
них допустим `transpose`. Другие Engine bindings и transpose для Property aliases
не поддерживаются этим Forge layout.

`ForgeMaterialCompiler` и сборщик SPIR-V используют одинаковое понижение Rune.
Properties, defaults и aliases сохраняются в SPIR-V-ассетах и asset bundle;
параметры меняются в runtime без повторной компиляции и без Slang у игрока.
Сырые Slang/SPIR-V stages должны сами соблюдать этот binding-контракт; автогенерация
объявлений выполняется для Rune stages.

Для проекции текущего Pass используйте встроенные `RuneProjection` и
`RuneInverseProjection` без Properties/SetMatrix. Для отдельной проекции источника
depth доступны CPU-методы `ForgeView.GetProjectionMatrices`; [примеры](../render-targets/).

Далее: [синтаксис Rune и параметры Pass](../../rune/),
[автоматические проходы](../automatic-passes/), [Compute](../compute-passes/).
