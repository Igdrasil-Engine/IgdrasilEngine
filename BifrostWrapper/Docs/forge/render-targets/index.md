---
title: Render targets, depth и несколько проходов
order: 3
category: Guides
tags: [forge, rune, vulkan, depth, stencil]
related-api: [ForgeRenderTarget, ForgeRenderPassOptions, ShaderRenderState, ForgeView]
---

## Сцена и постобработка

Откройте окно перед созданием GPU-ресурсов. Создайте цель для сцены, передайте
её текстуры материалу постобработки и запишите проходы в нужном порядке:

```csharp
using IgdrasilEngine.Engine.Bifrost.Forge;

using var scene = context.CreateRenderTarget(new ForgeRenderTargetOptions(1280, 720));
using var color = scene.GetColorTexture();
using var depth = scene.GetDepthTexture();
postMaterial.SetTexture(color);
postMaterial.SetDepthTexture(depth);

using var frame = window.BeginFrame();
if (frame is not null)
{
    frame.BeginPass(scene);
    frame.Draw(sceneMesh, sceneMaterial);
    frame.EndPass();
    frame.BeginPass(); // Без target — изображение окна.
    frame.Draw(fullscreenMesh, postMaterial);
    frame.EndPass();
    frame.Present();
}
```

По умолчанию target содержит Rgba8 и Depth32FloatStencil8. Доступны также
Rgba8Srgb, Rgba16Float, Rgba32Float, Depth32Float и Depth24Stencil8.
`ColorFormat = None` создаёт цель только с глубиной, `DepthFormat = None` —
только с цветом. Нужен хотя бы один attachment. Поддержку формата определяет GPU.
Одна цель поддерживает до восьми цветовых attachments и MSAA; фактические лимиты
и доступные sample counts зависят от GPU и выбранных форматов.
Размер фиксирован: при resize создайте новую цель и обновите привязки материалов.

## Несколько цветовых выходов и MSAA

```csharp
using var gbuffer = context.CreateRenderTarget(new ForgeRenderTargetOptions(1280, 720)
{
    ColorFormats = [ForgeRenderTargetColorFormat.Rgba8, ForgeRenderTargetColorFormat.Rgba16Float],
    DepthFormat = ForgeRenderTargetDepthFormat.Depth32FloatStencil8,
    Samples = 4
});
using var albedo = gbuffer.GetColorTexture(0);
using var normal = gbuffer.GetColorTexture(1);
using var depth = gbuffer.GetDepthTexture();
```

ColorFormats переопределяет одиночное ColorFormat. Пустой список создаёт цель
только с depth; None внутри списка запрещён. Возвращаемые текстуры имеют один
sample: Forge автоматически выполняет resolve после каждого прохода. Цвет
усредняется для float/normalized форматов; integer color и depth/stencil берутся
из sample zero. Мультисэмплированные attachments
сохраняются отдельно, поэтому следующий проход с Load продолжает исходный MSAA-рендер.
Load/Store и цвет очистки сейчас применяются одинаково ко всем цветовым attachments.
Индексированный ReadColorRgba8(i) поддерживает только Rgba8/Rgba8Srgb.

Samples принимает 1, 2, 4, 8, 16, 32 или 64. Неподдерживаемая комбинация
форматов/sample count завершается ошибкой без скрытого понижения качества.
Само окно остаётся single-sample: для MSAA рисуйте в offscreen target, затем в окно.

В Rune добавьте требования к layout в нужный Pass:

```text
ColorAttachments 2
Samples 4
```

Во Fragment используйте несколько выходов:

```hlsl
struct GBufferOutput
{
    float4 albedo : SV_Target0;
    float4 normal : SV_Target1;
};
GBufferOutput main(float2 uv : TEXCOORD0)
{
    GBufferOutput result;
    result.albedo = float4(1, 0, 0, 1);
    result.normal = float4(0, 0, 1, 1);
    return result;
}
```

Индекс SV_TargetN соответствует ColorFormats[N]. Размеры и форматы задаются C#,
Rune задаёт требуемые ColorAttachments и Samples. В C# те же ограничения доступны
через ForgeMaterialOptions.ColorAttachmentCount и Samples. Ноль/отсутствие
ограничения означает автоматический выбор pipeline под цель. Явное несовпадение
отвергается до записи рендера. Для MRT объявляйте ColorAttachments, чтобы материал
не подготавливал pipeline для одиночного attachment окна.
Требования сохраняются в SPIR-V-ассетах вместе с depth/stencil.

Каждую разрешённую цветовую текстуру можно передать в SetTexture другого материала.
Фиксированные входы Forge включают color, depth и unsigned ID texture. Дополнительные
цветовые и integer входы объявляются через Texture2D/UIntTexture2D Properties.
Форматы R32Uint, Rg32Uint и Rgba32Uint, readback и правила MSAA для ID описаны
в разделе [Object/Material ID](../surface-ids/).

Полученные текстуры освобождаются отдельно. Записанные проходы и draw-команды
удерживают ресурсы до завершения GPU. Draw без BeginPass сохраняет прежнее
поведение: один проход в окно. После первого явного прохода каждый draw должен
находиться между BeginPass/EndPass.

## Очистка и сохранение

Каждый проход по умолчанию очищает attachments и сохраняет результат.
Цвет очистки задаёт `frame.SetView`, глубину и stencil — `ForgeRenderPassOptions`.
Для продолжения ранее сохранённого изображения:

```csharp
frame.BeginPass(scene, new ForgeRenderPassOptions
{
    ColorLoad = ForgeAttachmentLoadOperation.Load,
    DepthLoad = ForgeAttachmentLoadOperation.Load,
    StencilLoad = ForgeAttachmentLoadOperation.Load
});
frame.Draw(overlayMesh, overlayMaterial);
frame.EndPass();
```

Load разрешён после Store. DontCare при сохранении делает содержимое недоступным
для последующего Load и sampling. Цвет окна можно загружать только после
предыдущего прохода в текущее изображение этого же кадра. Depth окна принадлежит
слоту frames-in-flight; для истории между кадрами создайте собственные targets.

Forge автоматически записывает переходы layout и барьеры между проходами.
Нельзя читать attachment, в который пишет текущий проход: чередуйте две цели.
Чтение до первого сохранения отвергается.
`target.ReadColorRgba8()` блокирует CPU до копирования с GPU и возвращает RGBA8
pixels. Это метод для экспорта и проверок; он поддерживает сохранённые Rgba8/Rgba8Srgb.

## Depth/stencil из C#

Задайте `ForgeMaterialDescription.Options` при создании материала:

```csharp
using IgdrasilEngine.Engine.Bifrost.Enums;
using IgdrasilEngine.Engine.Bifrost.Primitives.Shaders;

var options = new ForgeMaterialOptions
{
    DepthTest = true,
    DepthWrite = true,
    DepthCompare = CompareOperation.LessOrEqual,
    StencilTest = true,
    StencilFront = new ShaderStencilState
    {
        Compare = CompareOperation.Always,
        Pass = StencilOperation.Replace,
        Reference = 1,
        ReadMask = 0xff,
        WriteMask = 0xff
    },
    StencilBack = new ShaderStencilState { WriteMask = 0 }
};
```

Для каждой стороны настраиваются Compare, Reference, ReadMask, WriteMask,
Fail, Pass и DepthFail. Операции: Keep, Zero, Replace, IncrementClamp,
DecrementClamp, Invert, IncrementWrap и DecrementWrap.
StencilTest требует attachment со stencil. DepthBoundsTest, MinDepthBounds и
MaxDepthBounds требуют поддержки depthBounds на GPU; иначе pipeline выдаёт ошибку.
Диапазон depth — 0..1. Для reversed depth согласуйте проекцию, DepthCompare и ClearDepth.

## Проекция ForgeView для SSR

Rune получает `RuneProjection` и `RuneInverseProjection` автоматически в Vertex,
Fragment и Compute. Объявлять их в Properties и вызывать SetMatrix не требуется.
Матрицы соответствуют **текущему Pass**: его фактическому render target, текущему
ForgeView, FOV и near/far. Для окна берётся размер приобретённого изображения;
для offscreen — размер самой цели после Size/Scale/resize.

Чтобы использовать привычные имена без префикса, добавьте aliases:

```text
Bindings
{
    Engine Projection -> Projection
    Engine InverseProjection -> InverseProjection
}
```

После этого в коде стадий доступны `float4x4 Projection` и `InverseProjection`.
Одноимённые Matrix4x4 Properties удалите: обычные Properties остаются пользовательскими
значениями, автоматически не перезаписываются и не могут совпадать с именами aliases.

```csharp
pipeline.Execute(frame, width, height, drawScene, view: view);
```

Execute передаёт view каждому Pass, включая Compute. В ручном API задавайте камеру
через `frame.SetView(view)`. У graphics учитывается окончательный SetView внутри
активного Pass, как у native frame projection; у Dispatch камера фиксируется
при постановке команды. Изменения материалов не меняют автоматические матрицы.

Автоматическая проекция описывает выходную цель текущего Pass. Если InputDepth
получен из другого Pass с иной камерой или aspect ratio, для восстановления его
координат нужна матрица **производителя depth**. Для такой отдельной матрицы
используйте обычное Property и CPU-методы ниже. Размер выходной SSR-текстуры
сам по себе не определяет проекцию входной depth-текстуры.

### Явные матрицы на CPU

`ForgeView` рассчитывает ту же перспективную матрицу, которую native Forge
использует для фактических размеров render target. Получите обе матрицы одной
операцией и передайте их в Matrix4x4 Properties своего Rune-материала:

```csharp
var matrices = view.GetProjectionMatrices(scene.Options.Width, scene.Options.Height);
ssrMaterial.SetMatrix("Projection", matrices.Projection);
ssrMaterial.SetMatrix("InverseProjection", matrices.InverseProjection);
```

```text
Properties
{
    Matrix4x4 Projection = Identity
    Matrix4x4 InverseProjection = Identity
}
```

Для отдельных матриц доступны `view.GetProjection(width, height)` и
`view.GetInverseProjection(width, height)`. Расчёт выполняется на CPU без
окна или графического контекста. Результат использует column-vector соглашение
IgdrasilMath: камера смотрит вдоль отрицательной Z, Y перевёрнут для viewport
Forge, depth идёт от 0 у near plane до 1 у far plane. Перед `SetMatrix`
транспонировать результат не нужно.

Передавайте размер **цели, которая записала depth**, даже если SSR выполняется
в меньшем разрешении. У автоматической цели размеры можно получить до первого
Execute из её Rune-описания:

```csharp
var sceneOptions = shader.RenderTargets.Single(target => target.Name == "Scene")
    .GetOptions(width, height);
var matrices = view.GetProjectionMatrices(sceneOptions.Width, sceneOptions.Height);
pipeline.Parameters.SetMatrix("Projection", matrices.Projection);
pipeline.Parameters.SetMatrix("InverseProjection", matrices.InverseProjection);
pipeline.Execute(frame, width, height, drawScene, view: view);
```

Это учитывает `Size`, `Scale` и округление размеров Rune target. Используйте тот же
view, с которым нарисован источник depth. При изменении FOV, near/far или размеров
источника обновите параметры; сами методы не кэшируют размеры в ForgeView.
Нулевые размеры, невалидные параметры камеры и значения, для которых нельзя
построить конечную матрицу/inverse, вызывают ArgumentOutOfRangeException.

Речь о стандартной перспективе Forge; произвольная проекция в собственном Vertex,
jitter и reversed-Z требуют соответствующей матрицы этого шейдера.

## Настройки Rune

Состояние указывается внутри Pass рядом со стадиями Vertex/Fragment:

```text
DepthTest On
DepthWrite On
DepthCompare LessOrEqual
Stencil
{
    Ref 1
    ReadMask 0xff
    WriteMask 0xff
    Compare Always
    Pass Replace
    Fail Keep
    DepthFail Keep
    Back
    {
        WriteMask 0
    }
}
```

Stencil задаёт обе стороны; вложенные Front/Back переопределяют их. Блок включает
тест, `StencilTest Off` после него отключает. Булевы значения: On/Off и true/false.
`DepthBounds 0.1 0.9` включает проверку диапазона; `DepthBoundsTest Off` отключает её.

`DepthTexture On` добавляет во Fragment `Sampler2D RuneDepth` и функцию
`float RuneSampleDepth(float2 uv)`. Привяжите depth через SetDepthTexture как выше:

```text
Shader "DepthPreview"
{
    Pass "Main"
    {
        DepthTest Off
        DepthWrite Off
        DepthTexture On
        Vertex = """
        struct Out { float4 position : SV_Position; float2 uv : TEXCOORD0; };
        Out main(float3 p : POSITION)
        {
            Out result;
            result.position = float4(p.xy, 0, 1);
            result.uv = p.xy * 0.5 + 0.5;
            return result;
        }
        """
        Fragment = """
        float4 main(float2 uv : TEXCOORD0) : SV_Target
        {
            float d = RuneSampleDepth(uv);
            return float4(d, d, d, 1);
        }
        """
    }
}
```

Нужен fullscreen mesh в clip space. Depth — исходная, обычно нелинейная глубина
Vulkan 0..1. Для расстояния восстановите позицию через обратную проекцию или
формулу камеры. Depth sampler использует nearest/clamp. Для обычного Slang
эквивалентная привязка: `[[vk::binding(2, 0)]] Sampler2D RuneDepth;`.
Binding 1 остаётся цветовой текстурой: Forge требует SetTexture для draw, даже
если шейдер читает только depth. Отдельного sampling stencil сейчас нет.

При ручном API Rune задаёт состояние материала, а цели и порядок проходов задаёт C#.
Для декларативных целей и выполнения всей цепочки используйте
[автоматические Rune Pass](../automatic-passes/).
Для нескольких именованных Pass создайте отдельные материалы с нужным passName.
Например, один shader может содержать Geometry и Composite с разными Samples и
ColorAttachments. Выбор Pass не выполняет соседние проходы автоматически:

```csharp
using var geometry = context.CreateMaterial(shader, compiler, passName: "Geometry");
using var composite = context.CreateMaterial(shader, compiler, passName: "Composite");
frame.BeginPass(gbuffer);
frame.Draw(sceneMesh, geometry);
frame.EndPass();
frame.BeginPass();
frame.Draw(fullscreenMesh, composite);
frame.EndPass();
```

До Draw привяжите текстуры обоим материалам; Composite может читать результат Geometry.
Состояние и DepthTexture сохраняются при прекомпиляции SPIR-V и упаковке ассетов;
Slang для загрузки таких материалов игроку не нужен.

## Автоматическая проверка

Тест `ForgeRenderTargetIntegrationTests` проверяет результат пикселей после
цепочки depth/stencil-проходов, загрузку SPIR-V без Slang, отмену кадра,
Load/Store, запрет feedback и удержание ресурсов до завершения GPU.
Он собирает ошибки Vulkan Validation, включая synchronization validation.

Поместите актуальные Bifrost и GLFW в каталог запуска тестов или в путь поиска
нативных библиотек ОС. Установите Vulkan validation layers и задайте
`IGDRASIL_TEST_SLANGC` полным путём к slangc для текущей ОС:

```powershell
$env:IGDRASIL_TEST_SLANGC = (Resolve-Path ./tools/slang/bin/slangc.exe).Path
dotnet test IgdrasilProjectTests/IgdrasilProjectTests.csproj -c Release --filter FullyQualifiedName~ForgeRenderTargetIntegrationTests
```

Путь к компилятору зависит от установки. На Linux тесту нужен доступный X11/Wayland
дисплей; для headless CI подходят Xvfb и Vulkan software driver Lavapipe.
Без переменной тест пропускается, обычные тесты Rune/API выполняются без GPU.
`IGDRASIL_TEST_VULKAN_DEVICE` позволяет выбрать GPU по подстроке имени для проверки
на конкретном адаптере. GPU-тест выполняет варианты MRT с Samples 1 и 4, проверяет
оба цветовых выхода, resolve и частично покрытые пиксели на краях MSAA.
Пересобирайте native DLL и C#-обёртку вместе: новый API требует новых экспортов Bifrost.
