#pragma once
#include "RenderView.h"
#include "Mesh.h"
#include "Material.h"
#include "InstanceBuffer.h"
#include "RenderTarget.h"
#include "ComputeProgram.h"
#include "Detail/PassRequest.h"
#include <array>
#include <vector>
#include <cstdint>
namespace bifrost::forge
{
    namespace detail { struct WindowState; struct DrawRequest; }
    class RenderWindow;
    /// Move-only acquired frame. Destruction cancels an unfinished frame without throwing.
    class Frame
    {
        friend class RenderWindow;
        std::shared_ptr<detail::WindowState> _window;
        uint64_t _serial = 0;
        RenderView _view;
        std::array<uint32_t,4> _identity{};
        std::vector<detail::DrawRequest> _draws;
        std::vector<detail::PassRequest> _passes;
        bool _passActive = false;
        void CheckActive() const;
    public:
        Frame();
        ~Frame();
        Frame(Frame&&) noexcept;
        Frame& operator=(Frame&&) noexcept;
        Frame(const Frame&) = delete;
        Frame& operator=(const Frame&) = delete;
        explicit operator bool() const noexcept;
        void SetView(const RenderView& view);
        void SetDrawIdentity(uint32_t objectId, uint32_t materialId);
        void BeginPass(const RenderTarget* target = nullptr, const RenderPassOptions& options = {});
        void EndPass();
        void Dispatch(const ComputeProgram& program, const RenderTarget& target, uint32_t x, uint32_t y, uint32_t z,
            uint32_t colorIndex = 0, const Texture* inputColor = nullptr, const Texture* inputDepth = nullptr, const Texture* inputIds = nullptr);
        void Draw(const Mesh& mesh, const Material& material, const Matrix4& transform = {});
        /// Queues a draw with UV scale.xy and offset.zw, useful for texture atlases.
        void Draw(const Mesh& mesh, const Material& material, const Matrix4& transform, const std::array<float, 4>& uvTransform);
        void DrawInstanced(const Mesh& mesh, const Material& material, const InstanceBuffer& instances, const Matrix4& transform = {}, uint32_t instanceCount = 0);
        void Present();
        void Cancel() noexcept;
    };
}
