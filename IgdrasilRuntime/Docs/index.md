---
title: IgdrasilRuntime — игровой цикл Forge
description: Подключение ECS-сцен к Bifrost Forge без legacy GameWindow
order: 0
---

`GameApplication` — новая точка входа игры. Она владеет окном Forge, Vulkan-контекстом, очередью задач и сценами. Во время `Loaded` создаются GPU-ресурсы и загружается первая сцена; затем цикл выполняет ECS, ждёт задачи, записывает кадр Forge и показывает его.

```csharp
using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Engine.SceneManagement;

using var game = new GameApplication(new GameApplicationOptions
{
    Window = new() { Title = "My game", Width = 1280, Height = 720 },
    EnableValidation = true
});

game.Loaded += () =>
{
    var scene = CreateScene(game.Graphics); // Forge resources belong to this thread
    SceneManager.Add("main", scene);
    SceneManager.Load("main");
};
game.Run();
```

Для 3D-сцены добавь сущности с `FTransform3D`, `SceneCamera` и `MeshRenderer`. `MeshRenderer` хранит ссылки на `ForgeMesh` и `ForgeMaterial`, но не владеет ими: освобождай эти ресурсы в `Closing`, пока `Graphics` ещё доступен. Вызывай создание GPU-ресурсов и изменения сцены с потока приложения; из рабочих задач используй `GameApplication.Post`.

Старый монозапуск теперь называется `IgdrasilLegacy.InitializeWindow`/`IgdrasilLegacy.Start`. Если этот путь нужен, сцены надо подключать явно через `SceneManager.InitializeLegacy()`. Новый `Igdrasil` не запускает legacy `Renderer` и `CameraProcessor`, поэтому оба графических цикла не могут рисовать одну сцену одновременно.

Текущая миграция покрывает ECS, 3D-меши, камеры, окно, swapchain и Forge. Legacy input, sprite/text и render-pass компоненты пока остаются на старом пути; их адаптеры будут отдельными миграциями.
