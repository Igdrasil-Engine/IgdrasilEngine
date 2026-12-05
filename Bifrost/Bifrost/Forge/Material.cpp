#include "Material.h"
#include "Detail/ColorFormats.h"
#include "Vertex.h"
#include "InstanceData.h"
#include "Detail/MaterialState.h"
#include "Detail/MaterialProgramState.h"
#include "../Core/Pipelines/GraphicsPipeline.h"
#include "../Core/Shaders/Shader.h"
#include "../Utils/BifrostLogging.h"
#include <cmath>
#include <cstddef>
namespace bifrost::forge
{
    void Material::SetTexture(const Texture& texture)
    {
        if (!_state || !texture._state || _state->owner != texture._state->owner)
            throw std::invalid_argument("Material and texture must be valid handles from the same Forge context.");
        if (detail::IsUnsignedColor(texture.ColorFormat())) throw std::invalid_argument("Use an integer texture binding for unsigned textures.");
        if (texture._state->external && !texture._state->externalPublished)
            throw std::logic_error("External texture is not published for graphics sampling.");
        _state->texture = texture._state;
    }
    void Material::SetBaseColor(const std::array<float, 4>& color)
    {
        if (!_state) throw std::logic_error("Material handle is empty.");
        for (float v : color) if (!std::isfinite(v)) throw std::invalid_argument("Material color must be finite.");
        _state->color = color;
    }
    void Material::SetIdTexture(const Texture& texture)
    {
        if (!_state || !texture._state || texture._state->owner != _state->owner || detail::UnsignedChannels(texture.ColorFormat()) < 2) throw std::invalid_argument("IDs require a same-context unsigned RG/RGBA texture.");
        _state->idTexture = texture._state;
        if (!_state->texture) _state->texture = _state->fallback;
    }
    void Material::SetDepthTexture(const Texture& texture)
    {
        if (!_state || !texture._state || _state->owner != texture._state->owner || texture._state->aspect != ImageAspect::Depth)
            throw std::invalid_argument("Depth sampling needs a depth texture from the same Forge context.");
        _state->depthTexture = texture._state;
    }
}
namespace bifrost::forge::detail
{
    MaterialState::~MaterialState() = default;
    GraphicsPipeline& MaterialState::Pipeline(Format format, Format depthFormat) { return program->Pipeline(format, depthFormat); }
    GraphicsPipeline& MaterialState::Pipeline(const std::vector<Format>& formats, Format depthFormat, uint32_t samples) { return program->Pipeline(formats, depthFormat,samples); }
}
namespace bifrost::forge
{
    void Material::SetParameters(const uint8_t* data, size_t length)
    {
        if (!_state) throw std::logic_error("Empty parameter owner.");
        if (length > 16384 || length % 16 || (length && !data)) throw std::invalid_argument("Invalid parameter memory.");
        _state->parameters = length ? std::make_shared<const std::vector<uint8_t>>(data,data+length) : nullptr;
        if (!_state->texture) _state->texture = _state->fallback;
    }
    void Material::SetTextureParameter(uint32_t index, const Texture* texture)
    {
        if (!_state || index >= 8) throw std::invalid_argument("Invalid texture parameter index.");
        if (texture && (!texture->_state || texture->_state->owner != _state->owner || texture->_state->aspect != ImageAspect::Color))
            throw std::invalid_argument("Texture parameter requires a color texture from the same context.");
        if (texture && texture->_state->external && !texture->_state->externalPublished) throw std::logic_error("External texture is not published.");
        _state->textureParameters[index] = texture ? texture->_state : nullptr;
    }
}
