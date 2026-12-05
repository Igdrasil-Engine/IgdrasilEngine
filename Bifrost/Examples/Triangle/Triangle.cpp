#define NOMINMAX
#include "../Common/Bootstrap.h"
#include "../Common/ShaderFile.h"
#include "../../Bifrost/Core/Window/Window.h"
#include "../../Bifrost/Core/Frames/FrameLoop.h"
#include "../../Bifrost/Core/Commands/CommandBuffer.h"
#include "../../Bifrost/Core/Pipelines/GraphicsPipeline.h"
#include "../../Bifrost/Core/Shaders/Shader.h"
#include "../../Bifrost/Utils/BifrostLogging.h"
#include <atomic>
#include <chrono>
#include <iostream>
#include <thread>

using namespace bifrost;
namespace
{
    void Log(const BF_LogMessage* message, void* userData)
    {
        if (message->level >= BF_LOG_ERROR) ++*static_cast<std::atomic<uint32_t>*>(userData);
        if (message->level >= BF_LOG_WARNING)
        {
            std::cerr.write(message->message.data, static_cast<std::streamsize>(message->message.length));
            std::cerr << '\n';
        }
    }

    void RecordTriangle(const FrameContext& frame, GraphicsPipeline& pipeline)
    {
        ImageMemoryBarrier image{};
        image.image = frame.image;
        image.oldLayout = frame.previousLayout;
        image.newLayout = ImageLayout::ColorAttachmentOptimal;
        image.destinationAccess = AccessFlags::ColorAttachmentWrite;
        PipelineBarrierInfo begin{};
        begin.sourceStages = PipelineStage::TopOfPipe;
        begin.destinationStages = PipelineStage::ColorAttachmentOutput;
        begin.imageBarriers = {image};
        frame.commands->PipelineBarrier(begin);

        RenderingAttachment color{};
        color.view = frame.view;
        color.clearColor.float32 = {0.015f, 0.02f, 0.035f, 1.0f};
        RenderingInfo rendering{};
        rendering.area = {0, 0, frame.width, frame.height};
        rendering.colors = {color};
        frame.commands->BeginRendering(rendering);
        frame.commands->BindPipeline(pipeline);
        frame.commands->SetViewport({0, 0, static_cast<float>(frame.width), static_cast<float>(frame.height), 0, 1});
        frame.commands->SetScissor(rendering.area);
        frame.commands->Draw(3);
        frame.commands->EndRendering();

        image.oldLayout = ImageLayout::ColorAttachmentOptimal;
        image.newLayout = ImageLayout::PresentSource;
        image.sourceAccess = AccessFlags::ColorAttachmentWrite;
        image.destinationAccess = AccessFlags::None;
        PipelineBarrierInfo end{};
        end.sourceStages = PipelineStage::ColorAttachmentOutput;
        end.destinationStages = PipelineStage::BottomOfPipe;
        end.imageBarriers = {image};
        frame.commands->PipelineBarrier(end);
    }

    uint32_t Run(RenderBackend& backend, uint32_t frameLimit, bool smoke)
    {
        WindowOptions options{};
        options.Title = "Bifrost - triangle";
        options.Monitor = {100, 100, 960, 640, 60, 0};
        options.Resizable = true;
        options.CursorEnabled = true;
        options.Border = WindowBorder::Normal;
        options.Mode = WindowMode::Windowed;
        options.State = WindowState::Normal;
        Window window(&backend, options);
        auto& device = examples::CreateDevice(backend, *window.getBackendWindowData());
        auto& swapchain = window.getBackendWindowData()->CreateSwapChain(device);
        auto& frames = swapchain.CreateFrameLoop();
        auto& vertex = device.CreateShader(examples::LoadShader("triangle.vert.spv"));
        auto& fragment = device.CreateShader(examples::LoadShader("triangle.frag.spv"));
        auto& layout = device.CreatePipelineLayout({});
        GraphicsPipeline* pipeline = nullptr;
        Format pipelineFormat = Format::Undefined;
        uint32_t rendered = 0;
        bool resized = false, minimized = false, recreated = false;
        const auto deadline = std::chrono::steady_clock::now() + std::chrono::seconds(30);
        while (!window.getIsClosed() && (!frameLimit || rendered < frameLimit))
        {
            window.Update(); // Update may close the window and destroy its frame loop.
            if (window.getIsClosed()) break;
            if (frameLimit && std::chrono::steady_clock::now() > deadline) throw std::runtime_error("Frame limit timed out.");
            if (smoke && rendered == 30 && !resized) { window.SetSize(800, 600); resized = true; }
            if (smoke && rendered == 60 && !minimized)
            {
                window.SetState(WindowState::Minimized);
                window.Update();
                if (window.getIsClosed()) break;
                if (frames.BeginFrame().status != FrameStatus::Suspended) throw std::runtime_error("Minimized frame did not suspend.");
                window.SetState(WindowState::Normal);
                minimized = true;
            }
            auto next = frames.BeginFrame();
            if (next.status == FrameStatus::SurfaceLost) throw std::runtime_error("Window surface lost.");
            if (next.status != FrameStatus::Ready)
            {
                std::this_thread::sleep_for(std::chrono::milliseconds(10));
                continue;
            }
            recreated |= next.recreated;
            try
            {
                // Viewport/scissor handle size changes; a format change requires a new pipeline.
                if (!pipeline || pipelineFormat != next.frame.format)
                {
                    device.WaitIdle();
                    if (pipeline) device.DestroyResource(*pipeline);
                    pipeline = nullptr;
                    GraphicsPipelineProperties properties{};
                    properties.layout = &layout;
                    properties.stages = {{&vertex, ShaderStageFlags::Vertex}, {&fragment, ShaderStageFlags::Fragment}};
                    properties.state.colorFormats = {next.frame.format};
                    pipeline = &device.CreateGraphicsPipeline(properties);
                    pipelineFormat = next.frame.format;
                }
                RecordTriangle(next.frame, *pipeline);
            }
            catch (...) { frames.CancelFrame(next.frame); throw; }
            if (frames.EndFrame(next.frame) == FrameStatus::SurfaceLost) throw std::runtime_error("Window surface lost at present.");
            ++rendered;
        }
        if (smoke && (!resized || !minimized || !recreated || rendered != frameLimit)) throw std::runtime_error("Smoke run did not exercise resize/restore.");
        // A normal close already releases the swapchain. Its borrowed references are then invalid.
        if (!window.getIsClosed())
        {
            frames.WaitIdle();
            window.getBackendWindowData()->DestroySwapChain(swapchain);
        }
        device.WaitIdle();
        if (pipeline) device.DestroyResource(*pipeline);
        device.DestroyResource(layout);
        device.DestroyResource(vertex);
        device.DestroyResource(fragment);
        window.Close();
        return rendered;
    }
}

int main(int argc, char** argv)
{
    std::atomic<uint32_t> errors{0};
    bfSetLogCallback(Log, &errors);
    try
    {
        bool validation = false, smoke = false;
        uint32_t frameLimit = 0;
        for (int i = 1; i < argc; ++i)
        {
            const std::string argument(argv[i]);
            if (argument == "--validation") validation = true;
            else if (argument == "--smoke-test") { smoke = true; frameLimit = 120; validation = true; }
            else if (argument == "--frames" && i + 1 < argc)
            {
                const std::string count(argv[++i]); size_t used = 0;
                const auto value = std::stoul(count, &used);
                if (used != count.size() || !value || value > UINT32_MAX || count.front() == '-') throw std::runtime_error("--frames requires a positive 32-bit count.");
                frameLimit = static_cast<uint32_t>(value);
            }
            else throw std::runtime_error("Usage: BifrostTriangle [--validation] [--frames count] [--smoke-test]");
        }
        if (smoke && frameLimit < 90) throw std::runtime_error("Smoke test requires at least 90 frames.");
        auto backend = examples::CreateBackend(validation);
        const auto rendered = Run(*backend, frameLimit, smoke);
        backend->Shutdown();
        backend.reset();
        if (errors.load()) throw std::runtime_error("Bifrost reported errors; see the log above.");
        bfClearLogCallback();
        std::cout << "Triangle: " << rendered << " frames completed" << (smoke ? "; resize/minimize/restore passed" : "") << ".\n";
        return 0;
    }
    catch (const std::exception& error)
    {
        bfClearLogCallback();
        std::cerr << error.what() << '\n';
        return 1;
    }
}
