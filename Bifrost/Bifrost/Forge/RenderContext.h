#pragma once
#include "RenderWindow.h"
#include "WindowOptions.h"
#include "MeshData.h"
#include "TextureData.h"
#include "MaterialDescription.h"
#include "InstanceData.h"
#include "InstanceBuffer.h"
#include "RenderTarget.h"
#include "RenderTargetDescription.h"
#include "ComputeProgram.h"
#include <functional>
namespace bifrost { class RenderBackend; class LogicalDevice; class PhysicalDevice; class BackendWindowData; }
namespace bifrost::forge
{
    namespace detail { struct DeviceState; }
    /// Single-threaded render owner. Supply adapter composition once; create a window before resources.
    class RenderContext
    {
        std::shared_ptr<detail::DeviceState> _state;
        std::shared_ptr<detail::TextureState> GetWhiteTexture();
        std::vector<std::weak_ptr<detail::WindowState>> _windows;
    public:
        RenderContext(std::unique_ptr<RenderBackend> initializedBackend,
            std::function<LogicalDevice&(RenderBackend&, BackendWindowData&)> createDevice);
        ~RenderContext();
        RenderContext(const RenderContext&) = delete;
        RenderContext& operator=(const RenderContext&) = delete;
        RenderWindow OpenWindow(const WindowOptions& options = {});
        /// Physical device actually selected after a window has initialized the context.
        const PhysicalDevice& GetPhysicalDevice() const;
        Mesh CreateMesh(const MeshData& data);
        Texture CreateTexture(const TextureData& data);
        RenderTarget CreateRenderTarget(const RenderTargetDescription& description);
        /// Creates a compute-written RGBA8 UNORM texture, unavailable to materials until published.
        Texture CreateExternalTexture(uint32_t width, uint32_t height);
        Material CreateMaterial(const MaterialDescription& description);
        ComputeProgram CreateComputeProgram(const ShaderProperties& shader, Format outputFormat = Format::R8G8B8A8Unorm);
        InstanceBuffer CreateInstanceBuffer(const std::vector<InstanceData>& instances);
    };
}
