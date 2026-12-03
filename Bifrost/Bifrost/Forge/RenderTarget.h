#pragma once
#include "Texture.h"
namespace bifrost::forge
{
    namespace detail { struct RenderTargetState; }
    class RenderTarget
    {
        friend class RenderContext; friend class Frame;
        std::shared_ptr<detail::RenderTargetState> _state;
        void ReadColor(uint8_t* destination, size_t length, uint32_t index, bool integer) const;
    public:
        explicit operator bool() const noexcept { return bool(_state); }
        Texture ColorTexture(uint32_t index = 0) const;
        Texture DepthTexture() const;
        /// Blocking RGBA8 readback of previously stored color contents, intended for export and verification.
        void ReadColorRgba8(uint8_t* destination, size_t length, uint32_t index = 0) const;
        void ReadColorUint32(uint8_t* destination, size_t length, uint32_t index = 0) const;
    };
}
