#include "../../Bifrost/Forge/Forge.h"
#include "../Common/Bootstrap.h"
#include "../Common/ShaderFile.h"
#include "../Cube/CubeMatrices.h"
#include "SampleData.h"
#include "../../Bifrost/Utils/BifrostLogging.h"
#include <atomic>
#include <chrono>
#include <thread>
#include <iostream>
namespace forge = bifrost::forge;
namespace
{
    template<class Exception, class Action> void Reject(Action action)
    {
        try { action(); } catch (const Exception&) { return; }
        throw std::runtime_error("Forge accepted an invalid operation.");
    }
    void Log(const BF_LogMessage* message, void* data)
    {
        if (message->level >= BF_LOG_ERROR) ++*static_cast<std::atomic<uint32_t>*>(data);
        if (message->level >= BF_LOG_WARNING)
        { std::cerr.write(message->message.data, static_cast<std::streamsize>(message->message.length)); std::cerr << '\n'; }
    }
    uint32_t Run(bool validation, uint32_t limit, bool smoke)
    {
        forge::RenderContext context(examples::CreateBackend(validation), examples::CreateDevice);
        if (smoke)
        {
            Reject<std::logic_error>([&] { context.CreateMesh(SampleMesh()); });
            forge::WindowOptions invalid; invalid.width = 0;
            Reject<std::invalid_argument>([&] { context.OpenWindow(invalid); });
            forge::Frame empty; Reject<std::logic_error>([&] { empty.Present(); });
        }
        forge::WindowOptions options{}; options.title = "Bifrost Forge - cube";
        auto window = context.OpenWindow(options);
        auto mesh = context.CreateMesh(SampleMesh());
        auto texture = context.CreateTexture(SampleTexture());
        forge::MaterialDescription shaders{examples::LoadShader("forge.vert.spv"), examples::LoadShader("forge.frag.spv")};
        auto material = context.CreateMaterial(shaders); material.SetTexture(texture);
        if (smoke)
        {
            Reject<std::invalid_argument>([&] { context.CreateMesh({}); });
            auto badMesh = SampleMesh(); badMesh.indices[0] = UINT32_MAX;
            Reject<std::invalid_argument>([&] { context.CreateMesh(badMesh); });
            Reject<std::invalid_argument>([&] { context.CreateTexture({}); });
            Reject<std::invalid_argument>([&] { material.SetTexture({}); });
            // Exercise context shutdown while window/frame/resource handles still exist.
            forge::RenderWindow survivor; forge::Frame orphan; forge::Mesh heldMesh;
            {
                forge::RenderContext other(examples::CreateBackend(validation), examples::CreateDevice);
                forge::WindowOptions smallOptions; smallOptions.width = smallOptions.height = 128;
                survivor = other.OpenWindow(smallOptions);
                auto foreign = other.CreateTexture(SampleTexture());
                Reject<std::invalid_argument>([&] { material.SetTexture(foreign); });
                heldMesh = other.CreateMesh(SampleMesh());
                auto different = other.CreateMaterial(shaders); different.SetTexture(foreign);
                auto active = window.BeginFrame();
                if (active) Reject<std::invalid_argument>([&] { active.Draw(heldMesh,different); });
                orphan = survivor.BeginFrame();
            }
            if (orphan || survivor.Update()) throw std::runtime_error("Forge context shutdown left an active window/frame.");
        }
        forge::RenderView camera; camera.view.values[14] = -5;
        const auto start = std::chrono::steady_clock::now();
        uint32_t rendered = 0; bool resized = false, minimized = false, cancelled = false;
        while ((!limit || rendered < limit) && window.Update())
        {
            if (limit && std::chrono::steady_clock::now() - start > std::chrono::seconds(30)) throw std::runtime_error("Forge example timed out.");
            if (smoke && rendered == 30 && !resized) { window.SetSize(800,600); resized = true; }
            if (smoke && rendered == 60 && !minimized)
            {
                window.SetMinimized(true); window.Update();
                if (window.BeginFrame()) throw std::runtime_error("Minimized Forge window did not suspend.");
                window.SetMinimized(false); minimized = true;
            }
            auto frame = window.BeginFrame();
            if (!frame) { std::this_thread::sleep_for(std::chrono::milliseconds(10)); continue; }
            if (smoke && rendered == 3 && !cancelled) { cancelled = true; continue; } // RAII cancellation.
            frame.SetView(camera);
            if (smoke && rendered == 1)
            {
                Reject<std::logic_error>([&] { window.BeginFrame(); });
                Reject<std::logic_error>([&] { window.Update(); });
                Reject<std::invalid_argument>([&] { frame.Draw({},material); });
                auto invalid = camera; invalid.nearPlane = -1;
                Reject<std::invalid_argument>([&] { frame.SetView(invalid); });
            }
            const float seconds = std::chrono::duration<float>(std::chrono::steady_clock::now() - start).count();
            forge::Matrix4 model{cube::CubeMatrices::ForFrame(seconds, 1).model};
            if (!(smoke && rendered == 35)) frame.Draw(mesh,material,model); // Exercise an empty clear-only frame too.
            if (smoke && rendered == 10) frame.Draw(context.CreateMesh(SampleMesh()),material,model);
            if (smoke && rendered == 15)
            {
                auto temporary = context.CreateMaterial(shaders);
                temporary.SetTexture(context.CreateTexture(SampleTexture()));
                frame.Draw(mesh,temporary,model);
            }
            if (smoke && rendered == 20)
            {
                material.SetTexture(context.CreateTexture(SampleTexture()));
                material.SetBaseColor({0.8f,1,0.9f,1}); frame.Draw(mesh,material,model);
                material.SetTexture(texture); material.SetBaseColor({1,1,1,1}); // Draw retains the preceding snapshot.
            }
            if (smoke && rendered == 25) for (int i = 0; i < 20; ++i) frame.Draw(mesh,material,model);
            auto submitted = std::move(frame);
            if (frame) throw std::runtime_error("Moved Forge frame remained active.");
            submitted.Present();
            if (smoke && rendered == 1) Reject<std::logic_error>([&] { submitted.Present(); });
            ++rendered;
        }
        if (smoke)
        {
            if (!resized || !minimized || !cancelled || rendered != limit) throw std::runtime_error("Incomplete Forge smoke run.");
            auto pending = window.BeginFrame();
            if (pending) pending.Draw(mesh,material);
            window.Close();
            if (pending || window.Update()) throw std::runtime_error("Closing Forge window did not invalidate its frame.");
        }
        return rendered;
    }
}
int main(int argc, char** argv)
{
    std::atomic<uint32_t> errors{0}; bfSetLogCallback(Log,&errors);
    try
    {
        bool validation = false, smoke = false; uint32_t limit = 0;
        for (int i = 1; i < argc; ++i)
        {
            const std::string arg(argv[i]);
            if (arg == "--validation") validation = true;
            else if (arg == "--smoke-test") { smoke = validation = true; limit = 120; }
            else if (arg == "--frames" && i + 1 < argc)
            {
                const std::string count(argv[++i]); size_t used = 0; const auto n = std::stoul(count,&used);
                if (!n || n > UINT32_MAX || used != count.size() || count.front() == '-') throw std::invalid_argument("Invalid frame count.");
                limit = static_cast<uint32_t>(n);
            }
            else throw std::invalid_argument("Usage: BifrostForgeCube [--validation] [--frames count] [--smoke-test]");
        }
        if (smoke && limit < 90) throw std::invalid_argument("Smoke run needs at least 90 frames.");
        const auto rendered = Run(validation,limit,smoke);
        if (errors.load()) throw std::runtime_error("Forge logged errors; see above.");
        bfClearLogCallback(); std::cout << "Bifrost Forge: " << rendered << " frames completed" << (smoke ? "; lifetime/cancel/resize tests passed" : "") << ".\n";
        return 0;
    }
    catch (const std::exception& e) { bfClearLogCallback(); std::cerr << e.what() << '\n'; return 1; }
}
