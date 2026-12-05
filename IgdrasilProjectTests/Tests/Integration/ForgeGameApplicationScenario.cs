using System.Collections.Concurrent;
using IgdrasilEngine.Engine.Bifrost.Forge;
using IgdrasilEngine.Engine.Input;
using IgdrasilEngine.Engine.Runtime;
using IgdrasilEngine.Engine.Runtime.Task;

namespace IgdrasilProjectTests.Tests.Integration;

internal static class ForgeGameApplicationScenario
{
    internal static void Run()
    {
        var errors = new ConcurrentQueue<string>();
        ForgeLogging.SetCallback(message => { if (message.Level >= ForgeLogLevel.Error) errors.Enqueue(message.Message); });
        try
        {
            for (var run = 0; run < 2; run++)
            {
                using var application = new GameApplication(new GameApplicationOptions
                {
                    DeviceName = Environment.GetEnvironmentVariable("IGDRASIL_TEST_VULKAN_DEVICE"),
                    EnableValidation = true,
                    Window = new() { Width = 32, Height = 32, Title = "Forge application input lifecycle" }
                });
                application.FramePresented += _ => { if (application.PresentedFrames >= 3) application.RequestClose(); };
                application.Run();
                if (application.PresentedFrames != 3 || GameApplication.Current is not null || TaskManager.IsInitialized)
                    throw new InvalidOperationException("The real application did not complete and release its lifecycle.");
                // A stale ForgeInputSource would call DrainInput on the disposed window.
                InputSystem.UpdateSystem();
            }
        }
        finally { ForgeLogging.SetCallback(null); }
        if (!errors.IsEmpty) throw new InvalidOperationException(string.Join("\n",errors.Distinct().Take(8)));
    }
}
