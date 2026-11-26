#define BIFROST_FORGE_EXPORTS
#include "ForgeApi.h"
#include "ForgeHandleEntry.h"
#include "../../Vulkan/Forge/VulkanForgeBootstrap.h"
#include <mutex>
#include <unordered_map>
#include <cstring>
#include <cstdio>
#include <stdexcept>
namespace
{
    using namespace bifrost;
    std::mutex handlesMutex;
    std::unordered_map<uint64_t, std::shared_ptr<interop::ForgeHandleEntry>> handles;
    uint64_t nextHandle = 1;
    thread_local char lastError[2048]{};
    void Require(bool condition, const char* message) { if (!condition) throw std::invalid_argument(message); }
    void Drain()
    {
        std::vector<std::shared_ptr<interop::ForgeHandleEntry>> released;
        {
            std::lock_guard<std::mutex> lock(handlesMutex);
            for (auto it = handles.begin(); it != handles.end();)
            {
                if (it->second->pendingRelease && it->second->thread == std::this_thread::get_id())
                { released.push_back(it->second); it = handles.erase(it); }
                else ++it;
            }
        } // Destruction must occur outside the registry lock, on the rendering thread.
    }
    template<class T> uint64_t Put(std::shared_ptr<T> object)
    {
        auto entry = std::make_shared<interop::ForgeHandleEntry>(); entry->value = std::move(object);
        std::lock_guard<std::mutex> lock(handlesMutex);
        if (nextHandle == INT64_MAX) throw std::overflow_error("Forge handle space exhausted.");
        const auto id = nextHandle++; handles.emplace(id, std::move(entry)); return id;
    }
    template<class T> std::shared_ptr<T> Get(uint64_t id)
    {
        std::lock_guard<std::mutex> lock(handlesMutex);
        auto it = handles.find(id);
        Require(it != handles.end() && !it->second->pendingRelease, "Forge handle is invalid or released.");
        Require(it->second->thread == std::this_thread::get_id(), "Forge handles must be used on their creating thread.");
        auto* value = std::get_if<std::shared_ptr<T>>(&it->second->value);
        Require(value != nullptr, "Wrong Forge handle type."); return *value;
    }
    template<class Action> int32_t Guard(Action action) noexcept
    {
        lastError[0] = 0;
        try { Drain(); action(); return 0; }
        catch (const std::exception& e) { std::snprintf(lastError, sizeof(lastError), "%s", e.what()); }
        catch (...) { std::snprintf(lastError, sizeof(lastError), "%s", "Unknown native Forge failure."); }
        return 1;
    }
    template<class Action> int32_t Result(uint64_t* result, Action action) noexcept
    { if (result) *result = 0; return Guard([&] { Require(result != nullptr,"Missing Forge result pointer."); *result = action(); }); }
    forge::Matrix4 Matrix(const float* data)
    { Require(data != nullptr,"Missing matrix."); forge::Matrix4 result; std::memcpy(result.values.data(),data,64); return result; }
    std::array<float,4> Color(const float* data)
    { Require(data != nullptr,"Missing color."); std::array<float,4> result; std::memcpy(result.data(),data,16); return result; }
}
extern "C"
{
    uint32_t bfForgeAbiVersion() { return 1; }
    const char* bfForgeLastError() { return lastError; }
    void bfForgeRelease(uint64_t id)
    {
        try
        {
            std::shared_ptr<interop::ForgeHandleEntry> released;
            {
                std::lock_guard<std::mutex> lock(handlesMutex); auto it = handles.find(id); if (it == handles.end()) return;
                if (it->second->thread != std::this_thread::get_id()) { it->second->pendingRelease = true; return; }
                released = std::move(it->second); handles.erase(it);
            }
            if (released) Drain();
        }
        catch (...) { /* SafeHandle finalization must not throw across the ABI. */ }
    }
    int32_t bfForgeDrainReleases() { return Guard([] {}); }
    int32_t bfForgeCreateContextWithDevice(uint32_t backend, int32_t validation, const char* deviceName, uint64_t* result)
    {
        return Result(result,[&]
        {
            Require(backend == 1,"This Forge build supports the Vulkan backend (1).");
            Require(deviceName && *deviceName,"A nonempty GPU name is required.");
            const std::string name(deviceName);
            return Put(std::make_shared<forge::RenderContext>(vulkan::CreateForgeBackend(validation != 0),
                [name](RenderBackend& renderBackend, BackendWindowData& window) -> LogicalDevice&
                { return vulkan::CreateForgeDeviceWithName(renderBackend, window, name); }));
        });
    }
    int32_t bfForgeCreateContext(uint32_t backend, int32_t validation, uint64_t* result)
    {
        return Result(result,[&]
        {
            Require(backend == 1,"This Forge build supports the Vulkan backend (1).");
            return Put(std::make_shared<forge::RenderContext>(vulkan::CreateForgeBackend(validation != 0),vulkan::CreateForgeDevice));
        });
    }
    int32_t bfForgeOpenWindow(uint64_t context, const char* title, uint32_t width, uint32_t height, uint32_t slots, int32_t resizable, int32_t vsync, uint64_t* result)
    {
        return bfForgeOpenWindowWithPresentMode(context,title,width,height,slots,resizable,vsync,-1,result);
    }
    int32_t bfForgeOpenWindowWithPresentMode(uint64_t context, const char* title, uint32_t width, uint32_t height, uint32_t slots, int32_t resizable, int32_t vsync, int32_t presentMode, uint64_t* result)
    {
        return bfForgeOpenWindowConfigured(context,title,width,height,slots,resizable,vsync,presentMode,3,result);
    }
    int32_t bfForgeOpenWindowConfigured(uint64_t context, const char* title, uint32_t width, uint32_t height, uint32_t slots, int32_t resizable, int32_t vsync, int32_t presentMode, uint32_t preferredImageCount, uint64_t* result)
    {
        return Result(result,[&]
        {
            Require(title != nullptr,"Missing window title."); forge::WindowOptions p;
            p.title = title; p.width = width; p.height = height; p.framesInFlight = slots; p.resizable = resizable != 0; p.verticalSync = vsync != 0;
            Require(presentMode >= -1 && presentMode <= 3,"Invalid explicit present mode.");
            if (presentMode >= 0) p.presentMode = static_cast<PresentMode>(presentMode);
            p.preferredImageCount = preferredImageCount;
            return Put(std::make_shared<forge::RenderWindow>(Get<forge::RenderContext>(context)->OpenWindow(p)));
        });
    }
    int32_t bfForgeUpdateWindow(uint64_t window, int32_t* open)
    { if (open) *open = 0; return Guard([&] { Require(open != nullptr,"Missing result pointer."); *open = Get<forge::RenderWindow>(window)->Update() ? 1 : 0; }); }
    int32_t bfForgeCloseWindow(uint64_t window) { return Guard([&] { Get<forge::RenderWindow>(window)->Close(); }); }
    int32_t bfForgeResizeWindow(uint64_t window, uint32_t width, uint32_t height) { return Guard([&] { Get<forge::RenderWindow>(window)->SetSize(width,height); }); }
    int32_t bfForgeMinimizeWindow(uint64_t window, int32_t minimized) { return Guard([&] { Get<forge::RenderWindow>(window)->SetMinimized(minimized != 0); }); }
    int32_t bfForgeBeginFrame(uint64_t window, uint64_t* result)
    {
        return Result(result,[&]() -> uint64_t
        {
            auto frame = Get<forge::RenderWindow>(window)->BeginFrame();
            return frame ? Put(std::make_shared<forge::Frame>(std::move(frame))) : 0;
        });
    }
    int32_t bfForgeCreateMesh(uint64_t context, const void* vertices, uint64_t vertexCount, const uint32_t* indices, uint64_t indexCount, uint64_t* result)
    {
        return Result(result,[&]
        {
            Require(vertices && indices && vertexCount && indexCount && vertexCount <= UINT32_MAX && indexCount <= UINT32_MAX &&
                vertexCount <= SIZE_MAX / sizeof(forge::Vertex) && indexCount <= SIZE_MAX / sizeof(uint32_t),"Invalid mesh memory or counts.");
            forge::MeshData data; const auto* v = static_cast<const forge::Vertex*>(vertices);
            data.vertices.assign(v,v+size_t(vertexCount)); data.indices.assign(indices,indices+size_t(indexCount));
            return Put(std::make_shared<forge::Mesh>(Get<forge::RenderContext>(context)->CreateMesh(data)));
        });
    }
    int32_t bfForgeCreateTexture(uint64_t context, uint32_t width, uint32_t height, int32_t srgb, const uint8_t* pixels, uint64_t length, uint64_t* result)
    {
        return Result(result,[&]
        {
            Require(pixels && width && height && uint64_t(width)*height <= SIZE_MAX/4 && uint64_t(width)*height*4 == length,"Invalid RGBA8 texture memory or size.");
            forge::TextureData data; data.width = width; data.height = height; data.srgb = srgb != 0; data.rgba.assign(pixels,pixels+size_t(length));
            return Put(std::make_shared<forge::Texture>(Get<forge::RenderContext>(context)->CreateTexture(data)));
        });
    }
    int32_t bfForgeUpdateTexture(uint64_t texture, uint32_t width, uint32_t height, int32_t srgb, const uint8_t* pixels, uint64_t length)
    {
        return Guard([&]
        {
            Require(pixels && width && height && uint64_t(width)*height <= SIZE_MAX/4 && uint64_t(width)*height*4 == length,
                "Invalid RGBA8 texture memory or size.");
            forge::TextureData data; data.width = width; data.height = height; data.srgb = srgb != 0;
            data.rgba.assign(pixels,pixels+size_t(length));
            Get<forge::Texture>(texture)->Update(data);
        });
    }
    int32_t bfForgeCreateMaterial(uint64_t context, const char* vf, const uint8_t* vc, uint64_t vl, const char* ff, const uint8_t* fc, uint64_t fl, uint64_t* result)
    {
        return bfForgeCreateMaterialConfigured(context, vf, vc, vl, ff, fc, fl, 1, 1, 0, result);
    }
    int32_t bfForgeCreateMaterialConfigured(uint64_t context, const char* vf, const uint8_t* vc, uint64_t vl, const char* ff, const uint8_t* fc, uint64_t fl,
        int32_t depthTest, int32_t depthWrite, int32_t premultipliedAlphaBlend, uint64_t* result)
    {
        return Result(result,[&]
        {
            Require(vf && ff && vc && fc && vl && fl && vl <= SIZE_MAX && fl <= SIZE_MAX,"Invalid shader memory.");
            forge::MaterialDescription p; p.vertexShader.codeFormat = vf; p.vertexShader.code.assign(vc,vc+size_t(vl));
            p.fragmentShader.codeFormat = ff; p.fragmentShader.code.assign(fc,fc+size_t(fl));
            p.depthTest = depthTest != 0; p.depthWrite = depthWrite != 0;
            p.premultipliedAlphaBlend = premultipliedAlphaBlend != 0;
            return Put(std::make_shared<forge::Material>(Get<forge::RenderContext>(context)->CreateMaterial(p)));
        });
    }
    int32_t bfForgeSetTexture(uint64_t material, uint64_t texture) { return Guard([&] { Get<forge::Material>(material)->SetTexture(*Get<forge::Texture>(texture)); }); }
    int32_t bfForgeSetBaseColor(uint64_t material, const float* rgba) { return Guard([&] { Get<forge::Material>(material)->SetBaseColor(Color(rgba)); }); }
    int32_t bfForgeSetView(uint64_t frame, const float* matrix, float fov, float nearPlane, float farPlane, const float* clear)
    {
        return Guard([&] { forge::RenderView view; view.view = Matrix(matrix); view.verticalFovRadians = fov;
            view.nearPlane = nearPlane; view.farPlane = farPlane; view.clearColor = Color(clear); Get<forge::Frame>(frame)->SetView(view); });
    }
    int32_t bfForgeDraw(uint64_t frame, uint64_t mesh, uint64_t material, const float* matrix)
    { return Guard([&] { Get<forge::Frame>(frame)->Draw(*Get<forge::Mesh>(mesh),*Get<forge::Material>(material),Matrix(matrix)); }); }
    int32_t bfForgeDrawWithUv(uint64_t frame, uint64_t mesh, uint64_t material, const float* matrix, const float* uvTransform)
    { return Guard([&] { Get<forge::Frame>(frame)->Draw(*Get<forge::Mesh>(mesh),*Get<forge::Material>(material),Matrix(matrix),Color(uvTransform)); }); }
    int32_t bfForgePresent(uint64_t frame) { return Guard([&] { Get<forge::Frame>(frame)->Present(); }); }
    int32_t bfForgeCancel(uint64_t frame) { return Guard([&] { Get<forge::Frame>(frame)->Cancel(); }); }
}
