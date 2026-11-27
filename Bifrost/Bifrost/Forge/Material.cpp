#include "Material.h"
#include "Vertex.h"
#include "InstanceData.h"
#include "Detail/MaterialState.h"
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
}
namespace bifrost::forge::detail
{
    MaterialState::~MaterialState()
    {
        try
        {
            for (auto& p : pipelines) owner->device->DestroyResource(*p.second);
            if (fragment) owner->device->DestroyResource(*fragment);
            if (vertex) owner->device->DestroyResource(*vertex);
        }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
    }
    GraphicsPipeline& MaterialState::Pipeline(Format format)
    {
        auto found = pipelines.find(format); if (found != pipelines.end()) return *found->second;
        GraphicsPipelineProperties p{}; p.layout = owner->layout;
        p.stages = {{vertex, ShaderStageFlags::Vertex}, {fragment, ShaderStageFlags::Fragment}};
        p.state.colorFormats = {format}; p.state.depthFormat = Format::D32Sfloat;
        p.state.depthTest = depthTest;
        p.state.depthWrite = depthWrite;
        if (premultipliedAlphaBlend)
        {
            ColorBlendAttachment blend{};
            blend.enable = true;
            blend.sourceColor = BlendFactor::One;
            blend.destinationColor = BlendFactor::OneMinusSourceAlpha;
            blend.sourceAlpha = BlendFactor::One;
            blend.destinationAlpha = BlendFactor::OneMinusSourceAlpha;
            p.state.blends = {blend};
        }
        p.state.vertexBindings = {{0, sizeof(Vertex), VertexInputRate::Vertex}};
        p.state.vertexAttributes = {{0,0,Format::R32G32B32Sfloat,offsetof(Vertex,position)},
            {1,0,Format::R32G32Sfloat,offsetof(Vertex,uv)}, {2,0,Format::R32G32B32Sfloat,offsetof(Vertex,normal)}};
        if (instanced)
        {
            p.state.vertexBindings.push_back({1, sizeof(InstanceData), VertexInputRate::Instance});
            p.state.vertexAttributes.insert(p.state.vertexAttributes.end(), {{3,1,Format::R32G32B32A32Sfloat,0}, {4,1,Format::R32G32B32A32Sfloat,16}, {5,1,Format::R32G32B32A32Sfloat,32}, {6,1,Format::R32G32B32A32Sfloat,48}, {7,1,Format::R32G32B32A32Sfloat,64}, {8,1,Format::R32G32B32A32Sfloat,80}});
        }
        auto& pipeline = owner->device->CreateGraphicsPipeline(p);
        try { pipelines.emplace(format, &pipeline); } catch (...) { owner->device->DestroyResource(pipeline); throw; }
        return pipeline;
    }
}
