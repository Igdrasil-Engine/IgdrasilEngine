#pragma once
#include <memory>
namespace bifrost::forge
{
    namespace detail { struct MeshState; }
    class RenderContext; class Frame;
    /// Copyable resource handle. Queued frames retain their own references until GPU completion.
    class Mesh
    {
        friend class RenderContext; friend class Frame;
        std::shared_ptr<detail::MeshState> _state;
    public:
        Mesh() = default;
        explicit operator bool() const noexcept { return bool(_state); }
    };
}
