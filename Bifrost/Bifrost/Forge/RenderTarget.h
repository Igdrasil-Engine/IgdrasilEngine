#pragma once
#include "Texture.h"
namespace bifrost::forge
{
    namespace detail { struct RenderTargetState; }
    class RenderTarget
    {
        friend class RenderContext; friend class Frame;
        std::shared_ptr<detail::RenderTargetState> _state;
    public:
        explicit operator bool() const noexcept { return bool(_state); }
        Texture ColorTexture() const;
        Texture DepthTexture() const;
        /// Blocking RGBA8 readback of previously stored color contents, intended for export and verification.
        void ReadColorRgba8(uint8_t* destination, size_t length) const;
    };
}
