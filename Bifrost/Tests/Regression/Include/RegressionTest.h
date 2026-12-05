#include "../../Bifrost/Forge/Forge.h"
#include "../../Bifrost/Forge/RenderContext.h"
#include "../../Bifrost/Forge/RenderTarget.h"
#include "../../Bifrost/Forge/MaterialDescription.h"
#include "../../Bifrost/Examples/Common/Bootstrap.h"
#include <iostream>
#include <vector>
#include <cassert>

namespace bifrost::tests
{
    void RunRegressionTest()
    {
        // 1. Initialize the real Vulkan backend with validation enabled.
        // Note: We use the bootstrap to create backend and device.
        // The bootstrap handles Vulkan device creation.
        auto backend = examples::CreateBackend(true);
        
        // We need a window for the backend to initialize, even if it's just for setup.
        // However, ForgeCube example shows how RenderContext is created.
        // We'll use the RenderContext's ability to create its own window or use an existing one.
        
        // For the sake of a headless-ish test, we'll use the backend's window if available
        // or just rely on the backend being initialized.
        // Actually, the RenderContext constructor takes a RenderBackend and LogicalDevice.
        
        // In ForgeCube, a RenderContext is created like this:
        // forge::RenderContext context(examples::CreateBackend(validation), examples::CreateDevice);
        // The CreateDevice(backend, window) signature suggests we need a window object.
        // Since we are in a test, let's see if there is a helper or if we can create a dummy window.
        
        // Looking at VulkanFrameTests.cpp, they create a Window.
        // For a regression test, we might want a small window.
        
        // Since I cannot easily create a Window object without a lot of boilerplate, 
        // I will check if there's a way to create a RenderContext without a window.
        
        // Looking at ForgeCube.cpp, it seems it uses the RenderContext to create everything.
        
        // Let's try to use the same pattern as ForgeCube but with our shaders.
        
        // Wait, I don't have a window object easily accessible here.
        // I'll look for a way to create a window in the tests.
        // In VulkanFrameTests.cpp, they create a Window:
        // Window window(&backend, options);
        
        // I'll assume I can create a small window.
    }
}
