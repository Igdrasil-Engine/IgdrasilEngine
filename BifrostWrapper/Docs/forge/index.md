---
title: Bifrost Forge из C#
order: 2
category: Guides
tags: [bifrost, forge, csharp, interop]
---

Управляемый интерфейс находится в пространстве имён
`IgdrasilEngine.Engine.Bifrost.Forge`. Он вызывает встроенный C++ Forge через
версионированный C ABI из `Bifrost.dll`.

## Сборка и запуск примера

Текущая конфигурация — Windows x64 и .NET 8. Для сборки DLL нужны MSVC v142,
Windows SDK, Vulkan SDK и GLFW Win64, как в нативных примерах. Debug DLL использует
установленный вместе с Visual Studio отладочный C++ runtime.

Из корня репозитория:

```powershell
& ./Bifrost/Examples/ForgeCube.CSharp/Build.ps1
& ./artifacts/BifrostForgeCube.CSharp/Debug/net8.0/BifrostForgeCube.CSharp.exe --validation
```

Скрипт принимает `MSBuildPath`, `VulkanSdkDir` и необязательный `NuGetSource`.
`-Configuration Release` собирает оптимизированные native и managed версии для замеров.
Если зависимости уже есть в локальном кэше, можно восстановить их без внешнего feed:

```powershell
& ./Bifrost/Examples/ForgeCube.CSharp/Build.ps1 -NuGetSource "$env:USERPROFILE/.nuget/packages"
```

Проект примера копирует `cube.rune` и `Bifrost.dll` рядом с приложением.
Шейдер компилируется при запуске через Rune/Slang. При отдельном `dotnet build`
уже собранную DLL можно указать свойством `NativeBifrostPath`, а SDK —
`VulkanSdkDir`. Сам `BifrostWrapper` не требует GPU для компиляции.

`--frames 120` ограничивает число кадров. `--smoke-test` включает validation и
synchronization validation и проверяет 120 кадров, resize/minimize/restore,
отмену кадра, временные ресурсы, Dispose, финализацию, поток и контексты.
Нативные ошибки validation выводятся через существующий BF logging callback
и приводят к ненулевому коду завершения примера.

### Замер FPS

В C#-примере VSync выключен по умолчанию; `--vsync` включает его для сравнения.
Настройка библиотеки `ForgeWindowOptions.VerticalSync` по-прежнему задаётся приложением.
В активном цикле нет программного ограничителя кадров. Пауза 10 мс применяется
только когда `BeginFrame` не вернул кадр, например при свёрнутом окне.

```powershell
& ./Bifrost/Examples/ForgeCube.CSharp/Build.ps1 -Configuration Release
& ./artifacts/BifrostForgeCube.CSharp/Release/net8.0/BifrostForgeCube.CSharp.exe --benchmark
# Сравнение с VSync:
& ./artifacts/BifrostForgeCube.CSharp/Release/net8.0/BifrostForgeCube.CSharp.exe --benchmark --vsync
```

Для поиска `slangc` требуется `VULKAN_SDK` или PATH, как описано ниже.
Режим измеряет 10 секунд после 2 секунд прогрева; компиляция шейдеров и загрузка
ресурсов не входят в интервал. Выводятся средний FPS, среднее время кадра,
p50/p95/p99, выбранные GPU и present mode. Validation по умолчанию выключена.
Сцена: один текстурированный куб, один draw call, окно 960×640, два кадра в полёте.
Не изменяйте размер и не сворачивайте окно во время замера.

Это время полного цикла приложения между завершениями `Present`, включая ожидания
GPU/оконной системы, а не GPU timestamp или задержка вывода на экран. Mailbox
может заменять кадры до показа; FPS не означает число уникальных показанных кадров.
При недоступности Mailbox/Immediate драйвер может выбрать FIFO даже с выключенной
настройкой VSync. Замер одного куба не характеризует производительность сложной сцены.

Контрольный замер 24.11.2026: Core i7-11800H, выбранный Forge Intel UHD Graphics
(драйвер 30.0.101.2079), Release, validation выключена:

| Режим | FPS | Среднее, мс | p50, мс | p95, мс | p99, мс |
| --- | ---: | ---: | ---: | ---: | ---: |
| VSync / FIFO | 144,4 | 6,923 | 6,911 | 8,194 | 10,473 |
| Без VSync / Immediate | 2126,9 | 0,470 | 0,418 | 0,808 | 1,069 |

Другой завершённый прогон Immediate дал 2301,3 FPS; числа зависят от нагрузки
системы и режима питания. RTX 3070 Laptop в этих замерах не использовалась.
Сырые результаты сохранены в `artifacts/BifrostForgeBenchmark/vsync.txt`,
`uncapped-1.txt` и `uncapped-2.txt`.

## Минимальный цикл

```csharp
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Mathematics.Matrices;
using IgdrasilEngine.Engine.Mathematics.Vectors;

using var context = ForgeContext.CreateVulkan(validation: true);
using var window = context.OpenWindow(new ForgeWindowOptions { Title = "Forge" });
using var mesh = context.CreateMesh(vertices, indices);
using var texture = context.CreateTexture(width, height, rgbaPixels);
using var material = context.CreateMaterial(shaderDescription);
material.SetTexture(texture);
var view = FMatrix4x4.Identity;
FMatrix4x4.Translate(ref view, new FVector3(0, 0, -5));
var camera = new ForgeView { View = view };

while (window.Update())
{
    using var frame = window.BeginFrame();
    if (frame is null) { Thread.Sleep(10); continue; }
    frame.SetView(camera);
    frame.Draw(mesh, material, modelMatrix);
    frame.Present();
}
```

`BeginFrame()` возвращает `null`, если окно свёрнуто или изображение пока
недоступно. Выход из `using` без `Present()` отменяет кадр. Успешный `Present()`
завершает и освобождает его handle. `Close()` закрывает окно; `Dispose()` также
освобождает его управляемое представление.

## Данные и матрицы

`ForgeVertex` имеет размер 32 байта: `FVector3 Position` (offset 0), `FVector2 UV`
(12), `FVector3 Normal` (20). Индексы — `uint`. Пиксели — плотно упакованный RGBA8.
Создание ресурсов копирует данные в native memory; managed-массивы не остаются
закреплёнными после вызова.

Публичный интерфейс использует `IgdrasilMath`: `FMatrix4x4` и `FVector2/3/4`.
Передавайте обычные матрицы библиотеки **без ручного Transpose**. `FMatrix4x4`
хранит поля по строкам и применяет преобразование как `matrix * vector`. Внутренний
`ForgeMatrixPacking` переставляет элементы по столбцам для native Forge, сохраняя
математическое преобразование. Вызывающий код использует `FMatrix4x4.Translate`,
`RotateX`/`RotateY` и обычное умножение матриц. Проекцию с актуальным aspect ratio
вычисляет native Forge. `VerticalFieldOfView` задаётся в радианах; tint и clear color
передаются как `FVector4`. Сама библиотека математики не изменялась.

Остаётся действующим [контракт материалов Forge](../../../Bifrost/Docs/forge/index.md):
position/UV/normal, три mat4 и tint в binding 0, combined texture/sampler в binding 1.
Первый проход — opaque rendering с depth buffer.

## Владение и потоки

Все native-объекты обёрнуты в `SafeHandle`. P/Invoke автоматически удерживает
handles на время вызова. Создание контекста, окна, ресурсов, кадры и явный
`Dispose` выполняются на одном rendering thread. Обращение с другого потока
отклоняется до вызова GPU. Не переносите цикл на случайные continuation-потоки
через `await`; используйте один поток/диспетчер рендера.

Контекст закрывает связанные native-окна. После его Dispose операции дочерних
объектов выбрасывают `ObjectDisposedException`; сами дочерние handles всё ещё
можно и нужно освободить через Dispose. Native-снимки Draw удерживают ресурсы до
завершения GPU, поэтому временный mesh/материал/текстуру можно освободить после Draw.

Финализатор не вызывает GLFW/GPU с GC-потока. Он помечает native handle для
отложенного освобождения. Следующий вызов моста на owning thread или
`ForgeContext.DrainPendingReleases()` дренирует эту очередь. Перед завершением
rendering thread требуется детерминированный Dispose: финализация без следующего
обращения с owning thread не гарантирует освобождение до выхода из процесса.

`ForgeException` содержит текст native-ошибки. Сами C++-исключения не пересекают ABI.
Мост проверяет тип, существование и owning thread handles; адреса C++-объектов
не доступны вызывающему коду.

## Материал из Rune или Slang

```csharp
using IgdrasilEngine.Engine.Bifrost.Shaders.Rune.Syntax;
using IgdrasilEngine.Engine.Bifrost.Vulkan.Shaders.Compilation;

var compiler = VulkanShaderCompilerLibraryFactory.CreateForgeCompiler();
var shader = new RuneShaderDefinition("Shaders/cube.rune");
using var material = context.CreateMaterial(shader, compiler,
    passName: "Forward", warning: Console.Error.WriteLine);
material.SetTexture(texture);
```

Один сервис компиляции можно использовать для нескольких материалов. `slangc`
ищется в `VULKAN_SDK/Bin`, затем в PATH; явный путь передаётся в
`CreateForgeCompiler(slangCompilerPath)`. Компилятор нужен при запуске приложения.
SPIR-V создаётся во временной папке и сразу передаётся Forge; вручную сохранять
или загружать его не требуется. Пример C#-куба использует `cube.rune`, без
MSBuild-компиляции GLSL. Исходник также показывает точную раскладку ресурсов.

`IShaderDefinitionSource` может содержать Rune- или Slang-стадии. Rune-стадия
проходит сохранённый semantic lowerer, затем Slang-компилятор; Slang компилируется
напрямую. При нескольких pass требуется точное имя. Поддерживаются ровно vertex
и fragment со входом `main`. Ошибки `ShaderCompilationException` содержат имя
описания, pass, стадию и исходную диагностику Slang; предупреждения передаются
в callback. Компиляция синхронная, без кэша; создавайте материалы до цикла кадра.

Текущий native Forge использует фиксированный контракт: vertex-входы position
`float3` (location 0), uv `float2` (1), normal `float3` (2); set 0/binding 0 —
vertex uniform с column-major `model`, `view`, `projection`, `tint`; binding 1 —
fragment combined sampler (`Sampler2D` в Slang). Исходники должны соблюдать этот
контракт. Произвольные Rune `Properties`/`Bindings` пока отклоняются: механизм
настраиваемых material layouts ещё не реализован. Цвет и текстура задаются через
`SetBaseColor` и `SetTexture`. Отражение и автоматическая проверка shader layout
не выполняются. Пример нормалей рассчитан на вращение без неравномерного масштаба.

Для подготовки стадий отдельно от GPU доступен `compiler.Compile(shader)`;
результат передаётся в существующий `context.CreateMaterial(description)`.
Общий `ForgeMaterialCompiler` зависит только от `IShaderCompilerLibrary` и
`ShaderCompilationTarget`; настройка Vulkan остаётся в `BifrostVulkan`.

## Логирование и сохранённые утилиты

`ForgeLogging.SetCallback` — необязательный адаптер существующего процесса-wide
BF callback. Устанавливайте его до запуска рендера, очищайте после Dispose всех
контекстов. Он заменяет текущий глобальный BF callback. Строки копируются в managed
memory; исключения обработчика не выходят в native-код. Обработчик может вызываться
не с rendering thread и должен оставаться коротким.

Определения шейдеров, Rune/Slang-компиляция, проекции, render-path metadata,
RawImage, шрифты и генератор атласов сохранены. Результаты текущего компилятора
подключаются через `ForgeMaterialDescription.FromArtifacts(vertex, fragment)`:
адаптер принимает SPIR-V с entry point `main` и проверяет стадии. Связи ECS,
asset manager и редактора могут использовать Forge поверх этих моделей отдельно.

Старый managed render runtime на Silk.NET удалён: окна создаются через
`ForgeContext.OpenWindow`, GPU-ресурсы — через `CreateMesh/CreateTexture/CreateMaterial`,
кадры — через `ForgeWindow.BeginFrame`. `BifrostVulkan` теперь содержит compiler-ы
шейдеров и каталог render-path metadata; выполнение Vulkan находится в C++-адаптере.
Каталог описаний путей сам по себе не включает дополнительные проходы в Forge.

Сохранённые CPU-изображения можно загружать напрямую:

```csharp
using var stream = File.OpenRead("texture.png");
var image = new RawImage(stream);
using var texture = context.CreateTexture(image.Width, image.Height, image.Data);
```

`RawImage` находится в `IgdrasilEngine.Engine.Bifrost.Primitives.Image`.

Для validation исключите **BifrostForgeCube.CSharp.exe** в RTSS либо временно
закройте RTSS; исключение для C++-примера относится к другому процессу.

## Проверки

Пример из C# прошёл 120 кадров с включёнными validation/synchronization validation,
изменением размера и минимизацией. Проверены текстура, вращение, матрицы и обычное
закрытие окна. Smoke-run также проверяет работу с временными ресурсами, ошибками,
закрытым контекстом, чужим потоком и очередью финализаторов. В `IgdrasilProjectTests`
добавлены четыре NUnit-теста ABI-layout, соглашений матриц и shader artifact adapter.
Интеграция компилятора дополнительно проверяется шестью тестами выбора pass,
стадий, диагностики, ограничений layout и файлов стадий относительно Rune-описания.

Код и документация подготовлены с помощью ИИ.
