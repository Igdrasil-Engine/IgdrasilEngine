#include "../Bifrost/Vulkan/VulkanRenderBackend.h"
#include "../Bifrost/Vulkan/PhysicalDevices/VulkanPhysicalDevice.h"
#include "../Bifrost/Core/Window/Window.h"
#include "../Bifrost/Core/Frames/FrameLoop.h"
#include "../Bifrost/Core/Commands/CommandBuffer.h"
#include "../Bifrost/Core/Images/Image.h"
#include "../Bifrost/Utils/BifrostLogging.h"
#include <atomic>
#include <cstring>
#include <iostream>
using namespace bifrost;
void Check(bool condition, const char* message);
namespace
{
    void Capture(const BF_LogMessage* message, void* data)
    {
        if (message->level >= BF_LogLevel::BF_LOG_ERROR)
        {
            ++*static_cast<std::atomic<uint32_t>*>(data);
            std::cerr.write(message->message.data, static_cast<std::streamsize>(message->message.length)); std::cerr << '\n';
        }
    }
    void Record(const FrameContext& frame, uint32_t number)
    {
        Check(frame.image->getIsExternal(), "Swapchain image incorrectly owns its allocation.");
        ImageMemoryBarrier image{}; image.image = frame.image; image.newLayout = ImageLayout::ColorAttachmentOptimal;
        image.destinationAccess = AccessFlags::ColorAttachmentWrite;
        PipelineBarrierInfo begin{}; begin.sourceStages = PipelineStage::TopOfPipe; begin.destinationStages = PipelineStage::ColorAttachmentOutput;
        begin.imageBarriers = {image}; frame.commands->PipelineBarrier(begin);
        RenderingAttachment color{}; color.view = frame.view; color.clearColor.float32 = {float(number % 4) / 4, 0.25f, 0.5f, 1};
        RenderingInfo render{}; render.area = {0, 0, frame.width, frame.height}; render.colors = {color};
        frame.commands->BeginRendering(render); frame.commands->EndRendering();
        image.oldLayout = ImageLayout::ColorAttachmentOptimal; image.newLayout = ImageLayout::PresentSource;
        image.sourceAccess = AccessFlags::ColorAttachmentWrite; image.destinationAccess = AccessFlags::None;
        PipelineBarrierInfo end{}; end.sourceStages = PipelineStage::ColorAttachmentOutput; end.destinationStages = PipelineStage::BottomOfPipe;
        end.imageBarriers = {image}; frame.commands->PipelineBarrier(end);
    }
    bool RunWindow(bool requestMaintenance, const std::atomic<uint32_t>& errors)
    {
        const auto initialErrors = errors.load();
        vulkan::VulkanRenderBackend backend;
        vk::raii::Context probe; bool validation = false, sync = false;
        for (const auto& layer : probe.enumerateInstanceLayerProperties())
            if (std::strcmp(layer.layerName, "VK_LAYER_KHRONOS_validation") == 0) validation = true;
        if (validation)
        {
            const std::string layer = "VK_LAYER_KHRONOS_validation";
            for (const auto& extension : probe.enumerateInstanceExtensionProperties(layer))
                if (std::strcmp(extension.extensionName, VK_EXT_VALIDATION_FEATURES_EXTENSION_NAME) == 0) sync = true;
        }
        RenderBackendInitProperties init{}; init.applicationName = "Bifrost frames test";
        init.enableValidationLayers = validation; init.enableSynchronizationValidation = sync;
        init.validationLayers = {"VK_LAYER_KHRONOS_validation"}; backend.Initialize(init);
        WindowOptions options{}; options.Title = "Bifrost frame loop validation"; options.Monitor = {40,40,128,96,60,0};
        options.Resizable = true; options.CursorEnabled = true; options.Mode = WindowMode::Windowed;
        options.Border = WindowBorder::Normal; options.State = WindowState::Normal;
        Window window(&backend, options); Check(window.getHandle() != nullptr, "Test window creation failed.");
        auto* windowData = window.getBackendWindowData(); Check(windowData != nullptr, "Test surface creation failed.");
        vulkan::VulkanPhysicalDevice* physical = nullptr; uint32_t graphics = UINT32_MAX, present = UINT32_MAX;
        for (auto* candidate : backend.getPhysicalDevices())
        {
            auto* native = dynamic_cast<vulkan::VulkanPhysicalDevice*>(candidate);
            const auto queues = native->getInternal().getQueueFamilyProperties();
            uint32_t g = UINT32_MAX, p = UINT32_MAX;
            for (uint32_t i = 0; i < queues.size(); ++i)
            {
                if (g == UINT32_MAX && (queues[i].queueFlags & vk::QueueFlagBits::eGraphics)) g = i;
                if (p == UINT32_MAX && native->IsWindowSupported(i, windowData)) p = i;
            }
            if (g != UINT32_MAX && p != UINT32_MAX && native->HasExtension(VK_KHR_SWAPCHAIN_EXTENSION_NAME))
            { physical = native; graphics = g; present = p; break; }
        }
        Check(physical != nullptr, "No graphics/present device found for WSI test.");
        backend.SetPreferredPhysicalDevice(physical);
        LogicalDeviceProperties dp{}; dp.name = "frames"; dp.enabledExtensions = {VK_KHR_SWAPCHAIN_EXTENSION_NAME};
        dp.enabledFeatures = {"dynamicRendering"}; dp.queueProperties = {{graphics, {1.0f}, QueueCreateFlags::None}};
        if (graphics != present) dp.queueProperties.push_back({present, {1.0f}, QueueCreateFlags::None});
        bool maintenance = false;
        if (requestMaintenance)
        {
            const auto instanceExtensions = backend.getExtensions();
            auto instanceHas = [&instanceExtensions](const char* name)
            { for (auto* extension : instanceExtensions) if (std::strcmp(extension, name) == 0) return true; return false; };
            const char* extension = nullptr;
            if (physical->HasExtension(VK_KHR_SWAPCHAIN_MAINTENANCE_1_EXTENSION_NAME) && instanceHas(VK_KHR_SURFACE_MAINTENANCE_1_EXTENSION_NAME))
                extension = VK_KHR_SWAPCHAIN_MAINTENANCE_1_EXTENSION_NAME;
            else if (physical->HasExtension(VK_EXT_SWAPCHAIN_MAINTENANCE_1_EXTENSION_NAME) && instanceHas(VK_EXT_SURFACE_MAINTENANCE_1_EXTENSION_NAME))
                extension = VK_EXT_SWAPCHAIN_MAINTENANCE_1_EXTENSION_NAME;
            if (extension)
            {
                const auto features = physical->getInternal().getFeatures2<vk::PhysicalDeviceFeatures2, vk::PhysicalDeviceSwapchainMaintenance1FeaturesEXT>();
                maintenance = features.get<vk::PhysicalDeviceSwapchainMaintenance1FeaturesEXT>().swapchainMaintenance1;
                if (maintenance) { dp.enabledExtensions.push_back(extension); dp.enabledFeatures.insert("swapchainMaintenance1"); }
            }
            if (!maintenance) { window.Close(); backend.Shutdown(); return false; }
        }
        auto& device = backend.CreateLogicalDevice(dp);
        SwapChainProperties sp{}; sp.verticalSync = false;
        auto& swapchain = windowData->CreateSwapChain(device, sp);
        FrameLoopProperties fp{}; fp.acquireTimeout = 20'000'000ull; fp.requirePresentCompletion = requestMaintenance;
        auto& frames = swapchain.CreateFrameLoop(fp);
        uint32_t completed = 0; uint64_t generation = 0; bool resized = false;
        for (uint32_t attempt = 0; attempt < 256 && completed < 24; ++attempt)
        {
            glfwPollEvents();
            if (completed == 7 && !resized) { window.SetSize(160,112); glfwPollEvents(); resized = true; }
            auto next = frames.BeginFrame();
            if (next.status != FrameStatus::Ready)
            {
                Check(next.status != FrameStatus::SurfaceLost, "Surface lost during frame test."); continue;
            }
            generation = next.frame.generation;
            if (completed == 3) frames.CancelFrame(next.frame);
            else { Record(next.frame, completed); frames.EndFrame(next.frame); }
            ++completed;
        }
        Check(completed == 24 && resized && generation > 0, "WSI frame loop did not render/recreate after resize.");
        window.SetState(WindowState::Minimized);
        for (uint32_t i = 0; i < 32; ++i) glfwPollEvents();
        Check(frames.BeginFrame().status == FrameStatus::Suspended, "Minimized native window was not suspended.");
        window.SetState(WindowState::Normal); for (uint32_t i = 0; i < 32; ++i) glfwPollEvents();
        bool restored = false;
        for (uint32_t i = 0; i < 128 && !restored; ++i)
        {
            glfwPollEvents(); auto next = frames.BeginFrame();
            if (next.status == FrameStatus::Ready) { Record(next.frame, 24); frames.EndFrame(next.frame); restored = true; }
        }
        Check(restored, "Frame loop did not resume after restore.");
        frames.WaitIdle(); windowData->DestroySwapChain(swapchain); window.Close(); backend.Shutdown();
        Check(errors.load() == initialErrors, "Native WSI validation reported errors.");
        std::cout << "Vulkan WSI 25 frames, cancel, resize/minimize/restore passed; present fences " << (maintenance ? "enabled" : "baseline")
            << ", sync validation " << (sync ? "enabled" : "unavailable") << ".\n";
        return true;
    }
}
void RunVulkanFrameTests()
{
    std::atomic<uint32_t> errors{0}; bfSetLogCallback(Capture, &errors);
    try
    {
        RunWindow(false, errors);
        if (!RunWindow(true, errors)) std::cout << "Presentation fence extension unavailable; strict WSI variant skipped.\n";
        bfClearLogCallback(); Check(errors == 0, "Native WSI validation reported errors.");
    }
    catch (...) { bfClearLogCallback(); throw; }
}
