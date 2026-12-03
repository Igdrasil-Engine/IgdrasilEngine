#pragma once
#include "Texture.h"
#include <array>
namespace bifrost::forge
{
    namespace detail { struct MaterialState; }
    class RenderContext; class Frame;
    class Material
    {
        friend class RenderContext; friend class Frame;
        std::shared_ptr<detail::MaterialState> _state;
    public:
        void SetParameters(const uint8_t* data, size_t length);
        void SetTextureParameter(uint32_t index, const Texture* texture);
        Material() = default;
        explicit operator bool() const noexcept { return bool(_state); }
        /// Changes affect subsequently queued Draw calls; existing draws keep their snapshots.
        void SetTexture(const Texture& texture);
        void SetDepthTexture(const Texture& texture);
        void SetIdTexture(const Texture& texture);
        void SetBaseColor(const std::array<float, 4>& color);
    };
}
