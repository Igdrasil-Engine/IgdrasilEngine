#include "MaterialProgramState.h"
#include "ColorFormats.h"
#include "../Vertex.h"
#include "../InstanceData.h"
#include "../../Core/Pipelines/GraphicsPipeline.h"
#include "../../Core/Shaders/Shader.h"
#include "../../Utils/BifrostLogging.h"
#include <cstddef>
#include <algorithm>
namespace bifrost::forge::detail
{
    MaterialProgramState::~MaterialProgramState()
    {
        try
        {
            for (auto& p : pipelines) owner->device->DestroyResource(*p.second);
            if (fragment) owner->device->DestroyResource(*fragment);
            if (vertex) owner->device->DestroyResource(*vertex);
        }
        catch (const std::exception& e) { BF_LOG_ERROR(e.what()); }
    }
    GraphicsPipeline& MaterialProgramState::Pipeline(Format format, Format depthFormat)
    { return Pipeline(format == Format::Undefined ? std::vector<Format>{} : std::vector<Format>{format},depthFormat,1); }
    GraphicsPipeline& MaterialProgramState::Pipeline(const std::vector<Format>& formats, Format depthFormat, uint32_t samples)
    {
        const auto colorCount = std::count_if(formats.begin(),formats.end(),[](Format format) { return format != Format::Undefined; });
        if ((depthStencil.colorAttachmentCount && depthStencil.colorAttachmentCount != colorCount) || (depthStencil.samples && depthStencil.samples != samples))
            throw std::invalid_argument("Material ColorAttachments/Samples requirements do not match the render target.");
        const auto key = std::make_tuple(formats, depthFormat,samples);
        auto found = pipelines.find(key); if (found != pipelines.end()) return *found->second;
        GraphicsPipelineProperties p{}; p.layout = owner->layout;
        p.stages = {{vertex, ShaderStageFlags::Vertex}, {fragment, ShaderStageFlags::Fragment}};
        p.state.colorFormats = formats; p.state.samples = samples;
        p.state.depthFormat = depthFormat;
        if (depthFormat == Format::D24UnormS8Uint || depthFormat == Format::D32SfloatS8Uint) p.state.stencilFormat = depthFormat;
        p.state.depthTest = depthTest;
        p.state.depthWrite = depthWrite;
        p.state.depthCompare = depthStencil.depthCompare; p.state.stencilTest = depthStencil.stencilTest;
        p.state.stencilFront = depthStencil.front; p.state.stencilBack = depthStencil.back;
        p.state.depthBoundsTest = depthStencil.depthBoundsTest; p.state.minDepthBounds = depthStencil.minDepthBounds; p.state.maxDepthBounds = depthStencil.maxDepthBounds;
        if (premultipliedAlphaBlend && !formats.empty())
        {
            if (std::any_of(formats.begin(),formats.end(),IsUnsignedColor)) throw std::invalid_argument("Integer color attachments require blending disabled.");
            ColorBlendAttachment blend{};
            blend.enable = true;
            blend.sourceColor = BlendFactor::One;
            blend.destinationColor = BlendFactor::OneMinusSourceAlpha;
            blend.sourceAlpha = BlendFactor::One;
            blend.destinationAlpha = BlendFactor::OneMinusSourceAlpha;
            p.state.blends.assign(formats.size(),blend);
        }
        p.state.vertexBindings = {{0, sizeof(Vertex), VertexInputRate::Vertex}};
        p.state.vertexAttributes = {{0,0,Format::R32G32B32Sfloat,offsetof(Vertex,position)},
            {1,0,Format::R32G32Sfloat,offsetof(Vertex,uv)}, {2,0,Format::R32G32B32Sfloat,offsetof(Vertex,normal)}};
        if (instanced)
        {
            p.state.vertexBindings.push_back({1, sizeof(InstanceData), VertexInputRate::Instance});
            p.state.vertexAttributes.push_back({9,1,Format::R32Uint,offsetof(InstanceData,identity)});
            p.state.vertexAttributes.insert(p.state.vertexAttributes.end(), {{3,1,Format::R32G32B32A32Sfloat,0}, {4,1,Format::R32G32B32A32Sfloat,16}, {5,1,Format::R32G32B32A32Sfloat,32}, {6,1,Format::R32G32B32A32Sfloat,48}, {7,1,Format::R32G32B32A32Sfloat,64}, {8,1,Format::R32G32B32A32Sfloat,80}});
        }
        auto& pipeline = owner->device->CreateGraphicsPipeline(p);
        BF_LOG_WRITE(BF_LogLevel::BF_LOG_DEBUG, "Forge.Pipeline", "Created graphics pipeline.");
        try { pipelines.emplace(key, &pipeline); } catch (...) { owner->device->DestroyResource(pipeline); throw; }
        return pipeline;
    }
}
