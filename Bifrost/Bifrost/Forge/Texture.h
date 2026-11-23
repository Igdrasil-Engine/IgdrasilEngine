#pragma once
#include <memory>
namespace bifrost::forge
{
    namespace detail { struct TextureState; }
    class RenderContext; class Material;
    class Texture
    {
        friend class RenderContext; friend class Material;
        std::shared_ptr<detail::TextureState> _state;
    public:
        Texture() = default;
        explicit operator bool() const noexcept { return bool(_state); }
    };
}
