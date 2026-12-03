---
title: Синтаксис Rune и свойства проходов
order: 3
category: Rendering
tags: [rune, shaders, passes, properties, depth, msaa, compute]
related-api:
  - RuneShaderDefinition
  - ShaderPassDefinition
  - ShaderPassExecution
  - ShaderRenderState
  - ShaderRenderTargetDefinition
  - ForgeRenderPipeline
---

# Синтаксис Rune и свойства проходов

Rune описывает shader stages на Slang, свойства материала и расписание рендера.
Один `Shader` содержит общие `Properties`, необязательные `Bindings`, именованные
`RenderTarget` и один или несколько `Pass`. Для автоматического исполнения
создайте `ForgeRenderPipeline` и вызовите `Execute` один раз за кадр.

## Полный пример: Compute → Fullscreen

```text
Shader "GeneratedSurface"
{
    Properties
    {
        Float Exposure = 1
        Vector4 Tint = (1, 1, 1, 1)
        Texture2D Albedo = "white"
    }
    RenderTarget "Generated"
    {
        Size Viewport
        Scale 1
        ColorFormats Rgba8
        DepthFormat None
        Samples 1
        Storage On
    }
    Pass "Generate"
    {
        Order 0
        Target "Generated"
        Draw Compute
        Threads 8 8 1
        Dispatch Auto
        Compute = """
        void main(uint3 id : SV_DispatchThreadID)
        {
            float2 uv = (float2(id.xy) + 0.5) / float2(RuneOutputSize());
            RuneStore(id.xy, Albedo.SampleLevel(uv, 0) * Tint);
        }
        """
    }
    Pass "Display"
    {
        Order 1
        Target Window
        Draw Fullscreen
        InputColor "Generated"
        DepthTest Off
        DepthWrite Off
        Fragment = """
        float4 main(float2 uv : TEXCOORD0) : SV_Target
        {
            return RuneSampleColor(uv) * Exposure;
        }
        """
    }
}
```

```csharp
var shader = new RuneShaderDefinition("Assets/generated.rune");
var compiler = VulkanShaderCompilerLibraryFactory.CreateForgeCompiler(slangcPath);
using var pipeline = context.CreateRenderPipeline(shader, compiler);
pipeline.Parameters.SetFloat("Exposure", 1.25f);
pipeline.Parameters.SetTexture("Albedo", texture);

using var frame = window.BeginFrame();
if (frame is not null)
{
    pipeline.Execute(frame, width, height);
    frame.Present();
}
```

## Форма исходника

Пишите каждую директиву и каждую `{` / `}` блока на отдельной строке. Имена shader,
проходов, targets и текстур заключайте в двойные кавычки. Векторы/матрицы задаются
списком чисел через запятую в скобках. Комментарии `//` можно писать отдельными
строками. Регистр имён Properties и Pass имеет значение.

Стадии `Vertex`, `Fragment`, `Compute` задаются строкой пути или блоком между
тройными кавычками. Пути внешних stages разрешаются относительно файла Rune:

```text
Vertex = "stages/surface.rune"
Fragment = """
float4 main() : SV_Target { return float4(1, 0, 0, 1); }
"""
```

У Forge stages entry point называется `main`. Graphics Pass требует Vertex и
Fragment. В `Draw Fullscreen` Vertex можно опустить: Rune добавит треугольник
на весь экран и `float2 uv : TEXCOORD0`. Compute Pass содержит только Compute.
Для Scene Vertex-входы Forge: position `float3` location 0, UV `float2` location 1,
normal `float3` location 2. Системные матрицы graphics находятся в set 0/binding 0;
полный пример есть в [Forge](../forge/).

## Добавление параметров

`RuneProjection` и `RuneInverseProjection` встроены в Rune для Forge: они
автоматически описывают камеру и фактическую выходную цель текущего Pass, включая
Compute. Для имён без префикса доступны `Bindings { Engine Projection -> Projection }`
и `Engine InverseProjection -> InverseProjection` внутри того же блока. Properties
для этих aliases не нужны. [Подробности и матрицы источника depth](../forge/render-targets/).

```text
Properties
{
    Float Roughness "Шероховатость" = 0.5
    Vector3 LightDirection = (0, 1, 0)
    Matrix4x4 LocalTransform = Identity
    Texture2D NormalMap = "textures/normal.png"
}
```

Имена становятся доступны всем Rune stages. Человекочитаемая подпись после имени
необязательна и не меняет имя C# setter. Используйте `SetFloat`, `SetVector`,
`SetMatrix`, `SetTexture` на материале, compute-программе или их `Parameters`.
Для путей текстур вызовите `LoadTextures` с resolver своего загрузчика ассетов.

Полная таблица типов, матрицы, overrides, lifetime и binding layout:
[параметры и текстуры материалов](../forge/material-properties/).

## RenderTarget

| Директива | Значение и поведение |
| --- | --- |
| `Size Viewport` | Размер из `Execute`; значение по умолчанию |
| `Size 1024 512` | Фиксированные положительные width и height |
| `Scale 0.5` | Множитель Viewport; floor, минимум 1 пиксель; default 1 |
| `ColorFormats Rgba8 Rgba16Float` | Упорядоченные цветовые attachments, максимум 8 |
| `ColorFormats None` | Depth-only target |
| `DepthFormat Depth32FloatStencil8` | Depth/stencil по умолчанию |
| `Samples 4` | MSAA: 1, 2, 4, 8, 16, 32, 64 в пределах поддержки GPU; default 1 |
| `Storage On` | Разрешить compute-запись; default Off |

Цветовые форматы: `Rgba8`, `Rgba8Srgb`, `Rgba16Float`, `Rgba32Float`,
`R32Uint`, `Rg32Uint`, `Rgba32Uint`. Depth:
`None`, `Depth32Float`, `Depth24Stencil8`, `Depth32FloatStencil8`. Target должен
иметь хотя бы один цветовой или depth attachment. Имя `Window` зарезервировано.
`Storage On` требует Samples 1 и линейных цветовых форматов, поддерживаемых GPU.
MSAA color/depth resolve выполняет Forge; shader читает single-sample resolve.

MRT Fragment возвращает структуру с `SV_Target0`, `SV_Target1` и т. д.:

```hlsl
struct GBuffer { float4 color : SV_Target0; float4 normal : SV_Target1; };
GBuffer main()
{
    GBuffer output;
    output.color = float4(1, 0, 0, 1);
    output.normal = float4(0, 0, 1, 1);
    return output;
}
```

## Расписание и входы Pass

| Директива | Значение по умолчанию / смысл |
| --- | --- |
| `Order 0` | Сначала меньшие Order; равные сохраняют порядок объявления |
| `Target "Scene"` / `Target Window` | Куда пишет проход; default Window |
| `Draw Scene` | Callback C# с `ForgePassContext`; default для graphics |
| `Draw Fullscreen` | Автоматический fullscreen Draw |
| `Draw Compute` | Автоматический Dispatch; единственная стадия Compute |
| `InputColor "Scene" 1` | Читать attachment 1 в `RuneColor`; индекс default 0 |
| `InputDepth "Scene"` | Читать depth в `RuneDepth` / `RuneSampleDepth(uv)` |
| `InputIds "Scene" 1` | Читать Object/Material ID из Rg32Uint/Rgba32Uint через `RuneLoadIds(pixel)` |
| `ColorLoad Clear` | Clear / Load / DontCare; применяется ко всем цветовым attachments |
| `DepthLoad Clear` | Clear / Load / DontCare |
| `StencilLoad Clear` | Clear / Load / DontCare |
| `ColorStore Store` | Store / DontCare |
| `DepthStore Store` | Store / DontCare |
| `StencilStore Store` | Store / DontCare |
| `ClearDepth 1` | Значение очистки depth в [0,1] |
| `ClearStencil 0` | Значение очистки stencil |

Цвет очистки и камера передаются через `view` в `Execute`. Без InputColor
используется аргумент `texture` из Execute или белая текстура. `RuneSampleColor`
и `RuneSampleDepth` возвращают sampled значения; depth helper возвращает float.
Depth не линеаризуется автоматически.

Для Load или sampling нужен более ранний writer с Store. Цепочка не предполагает
историю предыдущего Execute. Нельзя читать активный output attachment: используйте
другую цель или ping-pong. При resize Forge создаёт новые цели и привязки.

Scene callback вызывается для каждого Scene Pass в заданном порядке:

```csharp
pipeline.Execute(frame, width, height, pass =>
{
    pass.Material.SetFloat("Roughness", 0.4f);
    pass.Frame.Draw(mesh, pass.Material, modelMatrix);
});
```

## Depth и stencil state Pass

| Директива | По умолчанию / смысл |
| --- | --- |
| `DepthTest On` | Проверять depth |
| `DepthWrite On` | Записывать depth |
| `DepthCompare Less` | Операция сравнения depth |
| `DepthTexture On` | Материал требует sampled depth; задайте InputDepth или SetDepthTexture |
| `DepthBoundsTest Off` | Требует аппаратную поддержку depthBounds |
| `DepthBounds 0 1` | Минимальная/максимальная границы depth |
| `StencilTest Off` | Включить stencil test |
| `ColorAttachments 2` | Требование к числу color attachments; пропуск означает автоматический выбор |
| `Samples 4` | Требование к MSAA target; пропуск означает автоматический выбор |

Сравнения: `Never`, `Less`, `Equal`, `LessOrEqual`, `Greater`, `NotEqual`,
`GreaterOrEqual`, `Always`. Для reversed depth согласуйте ClearDepth и DepthCompare.
Полноэкранный pass без depth target обычно использует DepthTest Off / DepthWrite Off.
`DepthBounds min max` также включает bounds test; если нужны только сохранённые
границы, укажите `DepthBoundsTest Off` после этой строки.

Stencil-блок включает тест и задаёт общие или отдельные Front/Back настройки:

```text
Stencil
{
    Ref 1
    ReadMask 0xFF
    WriteMask 0xFF
    Compare Always
    Fail Keep
    DepthFail Keep
    Pass Replace
    Back
    {
        Compare Equal
        Pass Keep
    }
}
```

`Ref` — reference value; `ReadMask` и `WriteMask` допускают десятичные и hex числа.
Операции: `Keep`, `Zero`, `Replace`, `IncrementClamp`, `DecrementClamp`, `Invert`,
`IncrementWrap`, `DecrementWrap`. Нужен depth-format со stencil. `Fail` применяется
при провале stencil test, `DepthFail` при провале depth, `Pass` при успешных тестах.

## Compute-настройки Pass

| Директива | Смысл |
| --- | --- |
| `OutputColor 0` | Индекс storage attachment для записи |
| `Threads 8 8 1` | Размер workgroup, default 8×8×1 |
| `Dispatch Auto` | ceil(width/ThreadsX), ceil(height/ThreadsY), 1; default |
| `Dispatch 160 90 1` | Явное число групп, не число потоков |

Укажите именованный Storage target; Window не подходит. `Dispatch Auto` требует
ThreadsZ 1. Rune добавляет `[numthreads(...)]` к main; собственный literal attribute
должен совпадать с Threads. Учитываются лимиты Vulkan-устройства.

`RuneOutputSize()` возвращает uint2; `RuneStore(pixel, value)` проверяет границы
выходного изображения. Цветовой выход — `RWTexture2D<float4> RuneOutput`.
Compute читает Properties, named textures, InputColor и InputDepth так же, как
graphics. Выходом compute служит один color attachment, прочие не меняются.
Load/store, очистка и depth/stencil raster state к Compute не применяются.
Внутреннюю синхронизацию invocations задаёт код kernel.

## Прекомпиляция и ручное выполнение

Сборщик может скомпилировать Rune в SPIR-V заранее. Properties/defaults, targets,
порядок, state и compute metadata сохраняются в ассете. Для готового SPIR-V Slang
в поставку игры не нужен. Ручной `CreateMaterial(shader, compiler, passName)`
создаёт только один материал: соседние Pass запускает `CreateRenderPipeline`,
либо вызывающий код через BeginPass/Draw/Dispatch.

Далее: [render targets, depth и MSAA](../forge/render-targets/),
[автоматические проходы](../forge/automatic-passes/),
[Compute-проходы](../forge/compute-passes/).

Стабильные индексы, integer outputs, UIntTexture2D, instancing и sample-zero resolve:
[Object ID и Material ID](../forge/surface-ids/).
