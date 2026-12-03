---
title: Compute в общей цепочке Rune Pass
order: 5
category: Guides
tags: [forge, rune, compute, storage-image, multipass]
related-api: [ForgeRenderPipeline, ForgeComputeProgram, ForgeComputeDescription, ShaderPassExecution]
---

## Генерация текстуры и вывод

Compute-проход записывает один цветовой attachment storage-цели. Результат можно
передать следующему Compute или графическому Pass через InputColor. Графический
проход также может заполнить цель, которую затем прочитает Compute.
Выполнение идёт на выбранном устройстве Vulkan в общей очереди Forge.

```text
Shader "ProceduralTexture"
{
    RenderTarget "Generated"
    {
        Size Viewport
        ColorFormats Rgba8
        DepthFormat None
        Storage On
    }
    Pass "Generate"
    {
        Target "Generated"
        Draw Compute
        Threads 8 8 1
        Dispatch Auto
        Compute = """
        void main(uint3 id : SV_DispatchThreadID)
        {
            float2 uv = (float2(id.xy)+0.5)/float2(RuneOutputSize());
            RuneStore(id.xy,float4(uv,0.25,1));
        }
        """
    }
    Pass "Display"
    {
        Target Window
        Draw Fullscreen
        InputColor "Generated"
        DepthTest Off
        DepthWrite Off
        Fragment = """
        float4 main(float2 uv : TEXCOORD0) : SV_Target { return RuneSampleColor(uv); }
        """
    }
}
```

```csharp
using var pipeline = context.CreateRenderPipeline(shader, compiler);
using var frame = window.BeginFrame();
if (frame is not null)
{
    pipeline.Execute(frame, width, height);
    frame.Present();
}
```

Callback drawScene нужен только для Draw Scene. Порядок задаётся как обычно:
Order, затем порядок объявления. Если у Pass только Compute и есть настройки
выполнения, Draw Compute выводится автоматически. У compute-прохода должна быть
ровно одна Compute-стадия с entry point main.

## Цели и bindings

Storage On добавляет compute-доступ к цветовым изображениям. Такие targets
имеют Samples 1 и линейные форматы Rgba8, Rgba16Float, Rgba32Float либо unsigned
R32Uint, Rg32Uint, Rgba32Uint, в пределах
поддержки GPU. Rgba8Srgb и MSAA для storage-выходов запрещены.
MSAA-цель можно читать через InputColor/InputDepth: используются её resolve-текстуры.

OutputColor выбирает индекс записываемого attachment, по умолчанию 0:

```text
Target "Intermediate"
OutputColor 1
InputColor "Scene" 0
InputDepth "Scene"
```

Остальные attachments не меняются и не становятся автоматически инициализированными.
Следующий consumer должен читать именно индекс, который записан ранее. Compute
может читать другой цветовой attachment той же цели; sampling собственного
выходного изображения одновременно с записью запрещён.

Layout compute отличается от графического layout Forge:

| Binding | Ресурс |
| --- | --- |
| set 0, binding 0 | RWTexture2D<float4> RuneOutput |
| set 0, binding 1 | Sampler2D RuneColor |
| set 0, binding 2 | Sampler2D RuneDepth |
| set 0, binding 3 | Uniform buffer числовых Properties |
| set 0, bindings 4–11 | До 8 Texture2D Properties |
| set 0, binding 13 | Sampler2D<uint4> RuneIds для InputIds |
| set 0, binding 14 | Автоматические RuneProjection/RuneInverseProjection |

RuneSampleColor(uv) читает InputColor, либо texture из Execute, либо белую текстуру.
RuneSampleDepth(uv) доступен при объявленном InputDepth. RuneOutputSize() возвращает
uint2 размеров выхода. RuneStore(uint2 pixel, float4 value) записывает только
координаты внутри изображения. В Source автоматически добавляется точный
vk::image_format для выбранного attachment.

Имена RuneOutput/RuneColor/RuneDepth и helper-функции зарезервированы. Это API
storage-текстур; произвольные storage buffers и вручную заданные uniform-блоки
не входят в текущий layout Forge. Именованные float/векторы/матрицы и текстуры
задаются через [Properties](../material-properties/) и работают также в Compute.

## Threads и Dispatch

Threads — число потоков в workgroup, по умолчанию 8 8 1. Rune добавляет
numthreads к void main. Собственный literal numthreads допустим, если он совпадает
с Threads. Общее число потоков ограничено 1024, фактические лимиты зависят от GPU.

Dispatch Auto вычисляет ceil(width/ThreadsX), ceil(height/ThreadsY), 1 по размеру
выходной цели после Scale/resize. Для Auto требуется ThreadsZ 1. Дополнительные
invocations на краях безопасно отбрасываются RuneStore.

`Dispatch 16 8 1` задаёт **число групп**, а не потоков. Нулевые группы отвергаются;
нативная часть также проверяет аппаратные пределы group counts и поддержку Compute
выбранной Forge graphics queue.

Compute не выполняет графическую очистку. Первый writer должен определить пиксели,
которые будут читать следующие проходы. Для частичных обновлений предварительно
заполните изображение более ранним проходом. ColorLoad/Store и depth/stencil state
не задаются на Compute: он пишет storage image напрямую. Глубину Compute может
читать, но его выходом служит цветовой storage attachment.

## Синхронизация и lifetime

Dispatch записываются между BeginRendering/EndRendering в тот же command buffer.
Forge переключает output в General для storage-записи, затем в sampled layout и
ставит барьеры Compute → Compute, Compute → Graphics и Graphics → Compute.
Синхронизация invocations внутри kernel остаётся частью самого шейдера.
Основы этих переходов описаны в [примерах синхронизации Vulkan](https://docs.vulkan.org/guide/latest/synchronization_examples.html).

Кадры удерживают программы, targets и входы до GPU fence. Отмена незапущенного
кадра не публикует результаты dispatch. Resize, SPIR-V-прекомпиляция и asset bundle
сохраняют все bindings, Threads, Dispatch и OutputColor. Прекомпилированный pipeline
работает без Slang на компьютере игрока.

## Ручной C# API

```csharp
var description = compiler.CompileCompute(shader, "Generate");
using var program = context.CreateComputeProgram(description);
using var target = context.CreateRenderTarget(new ForgeRenderTargetOptions(1280,720)
{
    Storage = true,
    DepthFormat = ForgeRenderTargetDepthFormat.None
});

frame.Dispatch(program, target, groupsX: 160, groupsY: 90);
// Затем можно читать target.GetColorTexture() в графическом проходе.
```

Dispatch вызывается вне активного графического BeginPass. InputColor/InputDepth
можно передать аргументами; без них используются белые fallback-текстуры.
Формат выхода программы должен совпадать с форматом attachment.
Для полной цепочки предпочтителен [CreateRenderPipeline/Execute](../automatic-passes/).

Compute получает `RuneProjection` и `RuneInverseProjection` для своей камеры и
размеров выходного target. Execute применяет переданный ForgeView перед каждым
Pass, включая Compute; для ручного Dispatch задавайте его через frame.SetView.
Объявлять Matrix4x4 Properties и вызывать SetMatrix для этих встроенных значений
не требуется. Соглашения и работа с чужим depth описаны в [разделе проекции](../render-targets/).

Для unsigned выходов RuneOutput и RuneStore используют uint/uint2/uint4 по числу
каналов. `InputIds`/`RuneLoadIds` и `UIntTexture2D` позволяют передавать ID без
преобразования во float; см. [Object/Material ID](../surface-ids/).
