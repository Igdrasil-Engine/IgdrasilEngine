# Render Task Queue - Single/Multi-threaded Mode

## Overview

The render task queue has been separated from other task categories to support switching between single-threaded and multi-threaded execution modes. This is essential for graphics APIs like OpenGL that don't support multi-threaded rendering.

## Initialization

### Single-threaded Mode (Default - for OpenGL)

```csharp
TaskManager.Initialize(renderMultiThreaded: false);
```

In this mode, render tasks must be explicitly processed on the render thread by calling `RenderUpdate()`.

### Multi-threaded Mode (for Vulkan, DirectX, etc.)

```csharp
TaskManager.Initialize(renderMultiThreaded: true, renderThreadCount: 4);
```

In this mode, render tasks are automatically processed by dedicated worker threads.

## Usage

### Adding Render Tasks

```csharp
// Method 1: Create task with Render category
var task = new SimpleTask(() => 
{
    // Render work here
    mesh.Draw();
}, () => true, () => false, false)
{
    Category = TaskCategory.Render,
    Priority = TaskPriority.High
};
TaskManager.AddTask(task);

// Method 2: Use AddRenderTask helper
TaskManager.AddRenderTask(() => 
{
    // Render work here
    mesh.Draw();
});

// Method 3: Add existing task as render task
var existingTask = new MyCustomTask();
TaskManager.AddRenderTask(existingTask); // Forces category to Render
```

### Processing Render Tasks (Single-threaded Mode)

```csharp
// In your render loop
while (isRunning)
{
    // Process all queued render tasks on the current thread
    TaskManager.RenderUpdate();
    
    // Other rendering code
    RenderScene();
    SwapBuffers();
}
```

### Switching Render Mode at Runtime

```csharp
// Switch from single-threaded to multi-threaded
TaskManager.SetRenderMode(multiThreaded: true, threadCount: 4);

// Switch from multi-threaded to single-threaded
TaskManager.SetRenderMode(multiThreaded: false);
```

**Note:** Switching modes will dispose the current render queue and create a new one. Any pending render tasks will be lost.

## Example: Render Engine Selection

```csharp
public class RenderSystem
{
    public void InitializeRenderer(RenderEngine engine)
    {
        switch (engine)
        {
            case RenderEngine.OpenGL:
                // OpenGL requires single-threaded rendering
                TaskManager.Initialize(renderMultiThreaded: false);
                Igdrasil.Logger.Info("Initialized OpenGL with single-threaded rendering");
                break;
                
            case RenderEngine.Vulkan:
            case RenderEngine.DirectX12:
                // Modern APIs support multi-threaded rendering
                TaskManager.Initialize(renderMultiThreaded: true, renderThreadCount: 4);
                Igdrasil.Logger.Info($"Initialized {engine} with multi-threaded rendering");
                break;
        }
    }
    
    public void RenderLoop()
    {
        while (!shouldClose)
        {
            // In single-threaded mode, this processes the queue
            // In multi-threaded mode, this is a no-op
            TaskManager.RenderUpdate();
            
            // Main rendering
            BeginFrame();
            RenderScene();
            EndFrame();
        }
    }
}
```

## Example: Loading Screen with Render Tasks

```csharp
public class LoadingScreen
{
    public void Show()
    {
        // Add animation update as render task
        TaskManager.AddRenderTask(() => 
        {
            UpdateSpinnerRotation();
            RenderSpinner();
        });
    }
    
    public void LoadAssetsAsync()
    {
        // Loading happens on IO thread
        TaskManager.AddTask(() => 
        {
            LoadTextures();
            LoadModels();
        }, TaskCategory.IO, TaskPriority.High);
        
        // GPU upload happens on render thread
        TaskManager.AddRenderTask(() => 
        {
            UploadTexturesToGPU();
            CreateVertexBuffers();
        });
    }
}
```

## Performance Considerations

### Single-threaded Mode (OpenGL)
- ✅ Compatible with all OpenGL contexts
- ✅ Simple and predictable execution
- ❌ Render tasks can only execute on render thread
- ❌ Must call `RenderUpdate()` regularly to process tasks

### Multi-threaded Mode (Vulkan/DirectX)
- ✅ Better CPU utilization
- ✅ Parallel command buffer recording
- ✅ Automatic task processing
- ❌ Requires thread-safe rendering API
- ❌ More complex synchronization

## Best Practices

1. **Initialize early**: Call `TaskManager.Initialize()` before creating any tasks
2. **Match mode to API**: Use single-threaded for OpenGL, multi-threaded for Vulkan/DirectX
3. **Regular updates**: In single-threaded mode, call `RenderUpdate()` every frame
4. **Avoid mode switching**: Switching modes is expensive - set it once at startup
5. **Use priorities**: Mark critical render tasks as `TaskPriority.Critical` or `High`

## Task Priority for Rendering

```csharp
// Critical: Frame-critical rendering (must happen this frame)
TaskManager.AddRenderTask(() => RenderMainScene())
{
    Priority = TaskPriority.Critical
};

// High: Important but can wait one frame
TaskManager.AddRenderTask(() => RenderUI())
{
    Priority = TaskPriority.High  
};

// Normal: Regular rendering work
TaskManager.AddRenderTask(() => RenderParticles())
{
    Priority = TaskPriority.Normal
};

// Low: Optional effects
TaskManager.AddRenderTask(() => RenderDebugOverlay())
{
    Priority = TaskPriority.Low
};
```

## Migration from Old System

### Old Code (Direct Queue)
```csharp
TaskManager.AddRenderTask(() => mesh.Draw());
```

### New Code (Category-based)
```csharp
// Still works the same way!
TaskManager.AddRenderTask(() => mesh.Draw());

// Or explicitly set category
var task = new SimpleTask(() => mesh.Draw(), ...);
task.Category = TaskCategory.Render;
TaskManager.AddTask(task);
```

The API is backward compatible - existing `AddRenderTask()` calls continue to work.
