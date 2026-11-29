#pragma once
#include "TextureData.h"
#include <memory>
namespace bifrost::forge
{
    namespace detail { struct TextureState; }
    class RenderContext; class Material;
    class Texture
    {
        friend class RenderContext; friend class Material; friend class RenderTarget;
        std::shared_ptr<detail::TextureState> _state;
    public:
        Texture() = default;
        explicit operator bool() const noexcept { return bool(_state); }
        /// Replaces all texels in an existing texture. Dimensions and color-space stay immutable.
        void Update(const TextureData& data);
        void ExportExternalHandles(void*& memory, void*& toCompute, void*& toGraphics, uint32_t& width, uint32_t& height);
        void PublishExternalWrite();
    };
}
