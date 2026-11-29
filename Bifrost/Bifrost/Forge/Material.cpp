#include "Material.h"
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
}
