#pragma once
#include "Texture.h"
#include "../Core/Shaders/ShaderProperties.h"
#include <memory>
namespace bifrost::forge
{
    namespace detail { struct ComputeProgramState; }
    class ComputeProgram
    {
        friend class RenderContext; friend class Frame;
        std::shared_ptr<detail::ComputeProgramState> _state;
    public:
        void SetParameters(const uint8_t* data, size_t length);
        void SetTextureParameter(uint32_t index, const Texture* texture);
        explicit operator bool() const noexcept { return bool(_state); }
    };
}
