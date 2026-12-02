---
title: Render targets, depth и несколько проходов
order: 3
category: Guides
tags: [forge, rune, vulkan, depth, stencil]
related-api: [ForgeRenderTarget, ForgeRenderPassOptions, ShaderRenderState]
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
Одна цель содержит максимум один цветовой attachment, без MSAA.
Размер фиксирован: при resize создайте новую цель и обновите привязки материалов.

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

Rune задаёт состояние материала; цели и порядок проходов задаёт C#.
Для нескольких именованных Pass создайте отдельные материалы с нужным passName.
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
Пересобирайте native DLL и C#-обёртку вместе: новый API требует новых экспортов Bifrost.
