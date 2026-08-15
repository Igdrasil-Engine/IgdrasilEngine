# Bifrost Vulkan Presentation Loop

Этот документ описывает, куда в текущем каркасе Bifrost нужно встраивать реальный Vulkan-рендер, не смешивая presentation-layer и renderer.

## Текущая цепочка

Сейчас поток кадра разбит на такие части:

1. `RenderWindow` следит за жизненным циклом окна и инвалидирует presentation-ресурсы на `FramebufferResize`.
2. `RenderBackendSession` управляет жизненным циклом бекенда и presentation-context для каждого окна.
3. `VulkanPresentationContext` владеет `Surface`, `Swapchain`, `ImageViews`, `Semaphore`, `Fence`.
4. `VulkanPresentationFrameCoordinator` умеет:
   - захватить следующий image через `TryBeginFrame`
   - сбросить fence через `ResetFrameFence`
   - выполнить `TryPresentFrame`
5. `VulkanPresentationLoopHost` связывает это в один вызов `TryProcessFrame(...)`.
6. `VulkanCommandSubmissionContext` собирает и выполняет `vkQueueSubmit`, не владея логикой render plan.

## Главная точка интеграции

Главная точка встраивания находится здесь:

- [VulkanPresentationLoopHost.cs](D:/Projects/CSharpProjects/IgdrasilEngine/BifrostVulkan/Core/VulkanPresentationLoopHost.cs)

Внутри `TryProcessFrame(...)` уже есть `TODO`, и именно туда должен подключаться твой renderer.

## Как должен выглядеть Vulkan flow

На уровне одного кадра поток должен быть таким:

```text
AcquireNextImage
-> ResetFence
-> RecordCommandBuffer
-> QueueSubmit(wait = imageAvailable, signal = renderFinished, fence = inFlight)
-> QueuePresent(wait = renderFinished)
```

В терминах текущего кода это значит:

1. `frameCoordinator.TryBeginFrame(context, out frame)` вызывает `vkAcquireNextImageKHR`.
2. `frameCoordinator.ResetFrameFence(frame)` подготавливает `frame.Resources.InFlightFence` к новому submit.
3. Твой render layer должен:
   - выбрать render plan / frame graph
   - записать `VkCommandBuffer`
   - собрать `VulkanCommandSubmissionRequest`
   - вызвать `VulkanCommandSubmissionContext.Submit(...)`
4. Внутри submit нужно:
   - ждать `frame.Resources.ImageAvailableSemaphore`
   - сигналить `frame.Resources.RenderFinishedSemaphore`
   - сигналить `frame.Resources.InFlightFence`
5. После этого `TryPresentFrame(frame, waitSemaphores)` вызывает `vkQueuePresentKHR`.

## Что уже доступно из каркаса

Из `VulkanPresentationFrame` доступны:

- `frame.Context`
- `frame.Sequence`
- `frame.ImageIndex`
- `frame.Resources.ImageAvailableSemaphore`
- `frame.Resources.RenderFinishedSemaphore`
- `frame.Resources.InFlightFence`

Из `VulkanPresentationContext` доступны:

- `Swapchain`
- `Images`
- `ImageViews`
- `ImageFormat`
- `Extent`
- `CurrentFrameResources`

Из `VulkanCommandSubmissionContext` доступны:

- `CreateDefaultRenderSubmission(...)`
- `Submit(...)`

Этого уже достаточно, чтобы поверх текущего слоя построить собственный declarative renderer.

## Что должен делать renderer

Текущий orchestration-слой специально не решает за renderer:

- какие render pass / dynamic rendering использовать
- как хранить command pools и command buffers
- как собирать descriptor sets
- как организовать lifetime GPU-ресурсов
- как строить declarative pipeline или frame graph

То есть Bifrost сейчас берет на себя:

- окно
- swapchain lifecycle
- frame sync primitives
- acquire/present orchestration

А твой renderer должен взять на себя:

- запись команд
- submit
- зависимости между этапами рендера
- ресурсы и пайплайны

## Где не стоит смешивать ответственность

Не стоит переносить в `VulkanPresentationContext`:

- draw calls
- shader binding
- descriptor allocation policy
- material system
- scene traversal

`VulkanPresentationContext` должен оставаться owner'ом presentation-инфраструктуры, а не всего рендера.

## Рекомендуемая архитектура поверх текущего слоя

Если хочешь сохранить декларативность, лучше держать такую схему:

```text
Scene / UI / Drawables
-> Render Plan Builder
-> Vulkan Render Executor
-> VulkanCommandSubmissionContext
-> VulkanPresentationLoopHost
```

Тогда:

- `Render Plan Builder` строит описание кадра
- `Vulkan Render Executor` превращает описание в `CommandBuffer`
- `VulkanCommandSubmissionContext` превращает это в безопасный `vkQueueSubmit`
- `VulkanPresentationLoopHost` координирует acquire/reset/present

## Базовый шаблон интеграции

Примерно так должен выглядеть внешний код:

```csharp
var coordinator = new VulkanPresentationFrameCoordinator();
var loopHost = new VulkanPresentationLoopHost(coordinator);
var submissionContext = new VulkanCommandSubmissionContext(backend);

loopHost.TryProcessFrame(context, frame =>
{
    // TODO: record Vulkan command buffers here
    var commandBuffers = new[] { recordedCommandBuffer };
    var submitRequest = submissionContext.CreateDefaultRenderSubmission(
        frame,
        commandBuffers,
        new[] { PipelineStageFlags.ColorAttachmentOutputBit });

    submissionContext.Submit(submitRequest);
});
```

## Что логично сделать следующим шагом

Если захочешь продолжить инфраструктуру, но все еще не лезть в actual rendering, дальше хорошо ложатся:

1. `VulkanFrameCommandResources`
2. `VulkanRenderExecutor`
3. отдельный `RenderPlan` / `FrameGraph` слой

Так presentation-слой останется тонким и не превратится в “скрытый рендерер”.
