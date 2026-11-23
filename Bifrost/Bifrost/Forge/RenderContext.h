#pragma once
#include "RenderWindow.h"
#include "WindowOptions.h"
#include "MeshData.h"
#include "TextureData.h"
#include "MaterialDescription.h"
#include <functional>
namespace bifrost { class RenderBackend; class LogicalDevice; class BackendWindowData; }
namespace bifrost::forge
{
    namespace detail { struct DeviceState; }
    /// Single-threaded render owner. Supply adapter composition once; create a window before resources.
    class RenderContext
    {
        std::shared_ptr<detail::DeviceState> _state;
        std::vector<std::weak_ptr<detail::WindowState>> _windows;
    public:
        RenderContext(std::unique_ptr<RenderBackend> initializedBackend,
            std::function<LogicalDevice&(RenderBackend&, BackendWindowData&)> createDevice);
        ~RenderContext();
        RenderContext(const RenderContext&) = delete;
        RenderContext& operator=(const RenderContext&) = delete;
        RenderWindow OpenWindow(const WindowOptions& options = {});
        Mesh CreateMesh(const MeshData& data);
        Texture CreateTexture(const TextureData& data);
        Material CreateMaterial(const MaterialDescription& description);
    };
}
