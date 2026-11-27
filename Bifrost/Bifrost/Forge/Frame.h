#pragma once
#include "RenderView.h"
#include "Mesh.h"
#include "Material.h"
#include "InstanceBuffer.h"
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
        std::vector<detail::DrawRequest> _draws;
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
        void Draw(const Mesh& mesh, const Material& material, const Matrix4& transform = {});
        /// Queues a draw with UV scale.xy and offset.zw, useful for texture atlases.
        void Draw(const Mesh& mesh, const Material& material, const Matrix4& transform, const std::array<float, 4>& uvTransform);
        void DrawInstanced(const Mesh& mesh, const Material& material, const InstanceBuffer& instances);
        void Present();
        void Cancel() noexcept;
    };
}
