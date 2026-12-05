---
title: Автоматическое выполнение Rune Pass
order: 4
category: Guides
tags: [forge, rune, render-pipeline, multipass]
related-api: [ForgeRenderPipeline, ForgeRenderPipelinePlan, ForgePassContext, ShaderPassExecution, ShaderRenderTargetDefinition]
---

## Одна цепочка на кадр

Rune может описывать именованные render targets, порядок выполнения Pass и
привязки цвета/depth между ними. Исполнитель поддерживает графические Pass Forge
со стадиями Vertex/Fragment и [compute-проходы](../compute-passes/) со storage-выходами.
Создайте pipeline один раз после открытия окна:

```csharp
using var pipeline = context.CreateRenderPipeline(shader, compiler);

using var frame = window.BeginFrame();
if (frame is not null)
{
    pipeline.Execute(frame, width, height,
        pass => pass.Frame.Draw(sceneMesh, pass.Material),
        texture: albedo,
        view: camera);
    frame.Present();
}
```

Execute записывает **все** проходы. Width/height — актуальный размер framebuffer
в пикселях. Present остаётся у вызывающего кода. Вызывайте Execute вне активного
явного BeginPass; внутри callback очередь уже находится в нужном проходе.

Для каждого `Draw Scene` callback вызывается один раз. В нём можно проверять
`pass.Name`, менять tint/текстуру материала и рисовать несколько объектов через
`pass.Frame.Draw(mesh, pass.Material, transform)`. Не вызывайте в callback
BeginPass, EndPass или Present. Для `Draw Fullscreen` callback не вызывается.
Если все проходы fullscreen, параметр drawScene можно не передавать.

Pipeline владеет материалами и целями, требует Dispose и работает на rendering
thread. Кадры удерживают записанные ресурсы до завершения GPU, в том числе при
Dispose pipeline после Execute и перед Present.

## Пример Rune

Ниже Geometry ожидает mesh в clip space. Для игровой сцены замените Vertex
стадию своим преобразованием model/view/projection.

```text
Shader "SceneWithPost"
{
    RenderTarget "Scene"
    {
        Size Viewport
        Scale 1
        ColorFormats Rgba8
        DepthFormat Depth32FloatStencil8
        Samples 4
    }
    Pass "Geometry"
    {
        Order 10
        Target "Scene"
        Draw Scene
        ColorAttachments 1
        Samples 4
        Vertex = """
        struct Out { float4 position : SV_Position; float2 uv : TEXCOORD0; };
        Out main(float3 p : POSITION, float2 uv : TEXCOORD0)
        {
            Out result; result.position = float4(p,1); result.uv = uv; return result;
        }
        """
        Fragment = """
        float4 main(float2 uv : TEXCOORD0) : SV_Target { return RuneSampleColor(uv); }
        """
    }
    Pass "Composite"
    {
        Order 20
        Target Window
        Draw Fullscreen
        InputColor "Scene" 0
        InputDepth "Scene"
        DepthTest Off
        DepthWrite Off
        Fragment = """
        float4 main(float2 uv : TEXCOORD0) : SV_Target
        {
            float4 color = RuneSampleColor(uv);
            float depth = RuneSampleDepth(uv);
            return float4(color.rgb * (1-depth), color.a);
        }
        """
    }
}
```

Fullscreen использует собственный треугольник. Если Vertex не указан, Rune
добавляет стандартный vertex shader с `SV_Position` и `TEXCOORD0`. Собственная
Vertex-стадия также допустима; она получает вершины fullscreen-треугольника.

В Fragment автоматического прохода доступны `RuneColor` и `RuneSampleColor(uv)`
на binding 1. InputColor выбирает target и индекс attachment; без него используется
texture из Execute или белая текстура. InputDepth привязывает разрешённую глубину
на binding 2 и добавляет `RuneDepth` / `RuneSampleDepth(uv)` без обязательного
DepthTexture On. Имена RuneColor/RuneDepth и соответствующие helper-функции
зарезервированы. Фиксированный layout поддерживает один цветовой и один depth input.

## Цели, размеры и порядок

RenderTarget содержит ColorFormats (список через пробел), DepthFormat и Samples.
Форматы и MSAA описаны в [руководстве по render targets](../render-targets/).
`ColorFormats None` создаёт цель только с глубиной. Имя Window зарезервировано
для swapchain и не может использоваться как input.

`Size Viewport` — размер из Execute, умноженный на Scale. Масштаб должен быть
конечным и положительным; результат округляется вниз, минимум один пиксель.
`Size 640 360` задаёт фиксированный размер. По умолчанию Size Viewport и Scale 1.
При изменении width/height pipeline транзакционно пересоздаёт собственные targets
и входные bindings. При ошибке создания прежние ресурсы сохраняются.

Order — целое число, по умолчанию 0. Проходы выполняются по возрастанию Order;
при равных значениях сохраняется порядок объявления. Каждому Pass нужно уникальное
непустое имя. Без явного Target используется Window, без Draw — Scene.
Неиспользуемые Pass не отбрасываются: Execute выполняет весь shader.

До GPU-аллокаций план проверяет существование целей, индексы входов,
ColorAttachments/Samples, наличие depth/stencil, feedback и чтение до записи.
Входы должны быть сохранены предыдущим проходом **текущего Execute**. Зависимости
не меняют объявленный порядок автоматически; переставьте Pass или задайте Order.
Для ping-pong используйте разные цели, например Scene → BlurA → BlurB → Window.

## Load/Store и ошибки

В Pass доступны ColorLoad/DepthLoad/StencilLoad (Load, Clear, DontCare),
ColorStore/DepthStore/StencilStore (Store, DontCare), ClearDepth и ClearStencil.
Настройки по умолчанию — Clear/Store, ClearDepth 1, ClearStencil 0.
Цвет очистки и камера приходят из view в Execute; callback может вызвать SetView
для своего scene-прохода. Перед каждым следующим проходом view применяется заново.

Load разрешён после Store более раннего прохода этой цепочки. DontCare при
сохранении запрещает последующее чтение. Автоматический pipeline не использует
неявную историю предыдущего Execute. Барьеры и resolve выполняет Forge.
После ошибки callback или записи прохода Execute отменяет весь приобретённый
кадр. Ошибки до начала записи, например неверные размеры, оставляют кадр вызывающему коду.

`new ForgeRenderPipelinePlan(shader)` проверяет расписание без GPU.
После Execute/Present можно вызвать `pipeline.ReadColorRgba8("Scene", 0)` для
блокирующей проверки RGBA8-выхода. GetColorTexture/GetDepthTexture возвращают
отдельно освобождаемые handles; после resize получите их заново для новых изображений.

## Прекомпиляция и совместимость

RenderTarget, Order, входы, режим Draw и load/store сохраняются в SPIR-V-ассетах
и asset bundle. CreateRenderPipeline принимает и RuneShaderDefinition, и
SpirVShaderDefinition; во втором случае Slang на компьютере игрока не требуется.

Ручные CreateMaterial(passName), BeginPass и EndPass остаются доступны. Execution
метаданные не заставляют отдельный материал автоматически запускать соседние Pass.
Для автоматического выполнения используйте CreateRenderPipeline/Execute.

Общие значения задаются через `pipeline.Parameters`, overrides конкретного
Pass — через `pipeline.GetParameters(passName)`. После изменения общих значений
вызовите `ApplyParameters()` перед назначением overrides. Подробности и загрузка
текстур: [Properties](../material-properties/), [синтаксис Rune](../../rune/).
