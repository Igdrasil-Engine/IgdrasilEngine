#pragma once
#include <memory>
namespace bifrost::forge
{
    namespace detail { struct InstanceBufferState; }
    class RenderContext; class Frame;
    class InstanceBuffer { friend class RenderContext; friend class Frame; std::shared_ptr<detail::InstanceBufferState> _state; public: InstanceBuffer() = default; explicit operator bool() const noexcept { return bool(_state); } };
}
