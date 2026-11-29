#include "LogicalDevice.h"
#include "../Shaders/Shader.h"
#include "../Shaders/ShaderPreparer.h"
#include "../Descriptors/DescriptorSetLayout.h"
#include "../Pipelines/PipelineLayout.h"
#include "../Pipelines/ComputePipeline.h"
#include "../Pipelines/GraphicsPipeline.h"
#include <set>
#include <cmath>
namespace bifrost
{
    namespace
    {
        void RequireParent(const LogicalDevice& device, const DeviceResource* resource)
        {
            if (!resource || resource->getIsReleased() || &resource->getDevice() != &device)
                throw std::invalid_argument("Pipeline resource must be live and belong to this device.");
        }
        void Stage(const LogicalDevice& device, const ShaderStage& stage)
        {
            RequireParent(device, stage.shader);
            const auto flags = static_cast<uint32_t>(stage.stage);
            if (!flags || (flags & (flags - 1)) || (flags & ~0x3fu) || stage.entryPoint.empty() ||
                stage.entryPoint.find('\0') != std::string::npos || !stage.shader->HasEntryPoint(stage.stage, stage.entryPoint))
                throw std::invalid_argument("Shader stage or entry point does not match the adapter's shader representation.");
            std::set<uint32_t> ids; uint64_t size = 0;
            for (const auto& constant : stage.specialization)
                if (constant.data.empty() || !ids.insert(constant.id).second || (size += constant.data.size()) > UINT32_MAX)
                    throw std::invalid_argument("Invalid specialization constant data or duplicate id.");
        }
    }
    std::unique_ptr<Shader> LogicalDevice::CreateShaderInternal(const ShaderProperties&)
    { throw std::logic_error("This adapter does not implement shaders."); }
    std::unique_ptr<PipelineLayout> LogicalDevice::CreatePipelineLayoutInternal(const PipelineLayoutProperties&)
    { throw std::logic_error("This adapter does not implement pipeline layouts."); }
    std::unique_ptr<ComputePipeline> LogicalDevice::CreateComputePipelineInternal(const ComputePipelineProperties&)
    { throw std::logic_error("This adapter does not implement compute pipelines."); }
    std::unique_ptr<GraphicsPipeline> LogicalDevice::CreateGraphicsPipelineInternal(const GraphicsPipelineProperties&)
    { throw std::logic_error("This adapter does not implement graphics pipelines."); }

    Shader& LogicalDevice::CreateShader(const ShaderProperties& p)
    {
        if (_released) throw std::logic_error("Device has been released.");
        if (p.code.empty()) throw std::invalid_argument("Shader representation must not be empty.");
        auto resource = CreateShaderInternal(p);
        if (!resource) throw std::runtime_error("Adapter returned an empty shader.");
        auto& result = *resource; _resources.push_back(std::move(resource)); return result;
    }
    Shader& LogicalDevice::CreateShader(ShaderPreparer& preparer, const ShaderPreparationRequest& request)
    {
        if (_released) throw std::logic_error("Device has been released.");
        auto selected = request;
        if (selected.outputFormat.empty())
        {
            const auto formats = GetShaderCodeFormats();
            if (formats.empty()) throw std::logic_error("Adapter did not declare a shader representation.");
            selected.outputFormat = formats.front();
        }
        return CreateShader(preparer.Prepare(selected));
    }
    PipelineLayout& LogicalDevice::CreatePipelineLayout(const PipelineLayoutProperties& p)
    {
        if (_released) throw std::logic_error("Device has been released.");
        for (auto* layout : p.setLayouts) RequireParent(*this, layout);
        uint32_t stages = 0;
        for (const auto& range : p.pushConstants)
        {
            const auto flags = static_cast<uint32_t>(range.stages);
            if (!flags || (flags & ~0x3fu) || (stages & flags) || !range.size || range.offset % 4 || range.size % 4 ||
                range.size > UINT32_MAX - range.offset)
                throw std::invalid_argument("Push constant ranges require unique stages, nonzero aligned sizes and valid bounds.");
            stages |= flags;
            for (const auto& other : p.pushConstants)
                if (&range != &other && range.offset < uint64_t(other.offset) + other.size && other.offset < uint64_t(range.offset) + range.size)
                    throw std::invalid_argument("Overlapping push constant ranges are not supported.");
        }
        auto resource = CreatePipelineLayoutInternal(p);
        if (!resource) throw std::runtime_error("Adapter returned an empty pipeline layout.");
        auto& result = *resource; _resources.push_back(std::move(resource)); return result;
    }
    ComputePipeline& LogicalDevice::CreateComputePipeline(const ComputePipelineProperties& p)
    {
        if (_released) throw std::logic_error("Device has been released.");
        RequireParent(*this, p.layout); Stage(*this, p.stage);
        if (p.stage.stage != ShaderStageFlags::Compute) throw std::invalid_argument("Compute pipeline requires a compute stage.");
        auto resource = CreateComputePipelineInternal(p);
        if (!resource) throw std::runtime_error("Adapter returned an empty compute pipeline.");
        auto& result = *resource; _resources.push_back(std::move(resource)); return result;
    }
    GraphicsPipeline& LogicalDevice::CreateGraphicsPipeline(const GraphicsPipelineProperties& p)
    {
        if (_released) throw std::logic_error("Device has been released.");
        RequireParent(*this, p.layout);
        std::set<ShaderStageFlags> stages;
        for (const auto& stage : p.stages)
        {
            Stage(*this, stage);
            if ((stage.stage != ShaderStageFlags::Vertex && stage.stage != ShaderStageFlags::Fragment) || !stages.insert(stage.stage).second)
                throw std::invalid_argument("Graphics pipelines currently accept one vertex and optional fragment stage.");
        }
        const auto& s = p.state;
        if (!stages.count(ShaderStageFlags::Vertex) || (!s.rasterizerDiscard && !s.colorFormats.empty() && !stages.count(ShaderStageFlags::Fragment)))
            throw std::invalid_argument("Graphics pipeline is missing a required vertex/fragment stage.");
        if (static_cast<unsigned>(s.topology) > 5 || static_cast<unsigned>(s.polygonMode) > 2 ||
            static_cast<unsigned>(s.cullMode) > 3 || static_cast<unsigned>(s.frontFace) > 1 || static_cast<unsigned>(s.depthCompare) > 7 ||
            !s.samples || s.samples > 64 || (s.samples & (s.samples - 1)))
            throw std::invalid_argument("Invalid graphics pipeline state.");
        if (s.primitiveRestart && s.topology != PrimitiveTopology::LineStrip && s.topology != PrimitiveTopology::TriangleStrip && s.topology != PrimitiveTopology::TriangleFan)
            throw std::invalid_argument("Primitive restart requires a strip or fan topology.");
        if (!std::isfinite(s.lineWidth) || s.lineWidth <= 0 || !std::isfinite(s.depthBiasConstant) || !std::isfinite(s.depthBiasClamp) ||
            !std::isfinite(s.depthBiasSlope) || !std::isfinite(s.minSampleShading) || s.minSampleShading < 0 || s.minSampleShading > 1)
            throw std::invalid_argument("Invalid floating-point rasterization/sample state.");
        if ((!s.sampleMask.empty() && s.sampleMask.size() != (s.samples + 31) / 32) ||
            (!s.blends.empty() && s.blends.size() != s.colorFormats.size()))
            throw std::invalid_argument("Sample mask or blend attachment count does not match the pipeline.");
        for (auto format : s.colorFormats) if (format == Format::Undefined) throw std::invalid_argument("Undefined color attachment format.");
        if ((s.depthTest || s.depthWrite) && s.depthFormat == Format::Undefined) throw std::invalid_argument("Depth state requires a depth format.");
        if (s.stencilTest && s.stencilFormat == Format::Undefined) throw std::invalid_argument("Stencil testing requires a stencil attachment.");
        if (!std::isfinite(s.minDepthBounds) || !std::isfinite(s.maxDepthBounds) || s.minDepthBounds < 0 || s.maxDepthBounds > 1 || s.minDepthBounds > s.maxDepthBounds)
            throw std::invalid_argument("Depth bounds must satisfy 0 <= min <= max <= 1.");
        for (const auto& face : {s.stencilFront, s.stencilBack})
            if (static_cast<unsigned>(face.compare) > 7 || static_cast<unsigned>(face.fail) > 7 || static_cast<unsigned>(face.pass) > 7 || static_cast<unsigned>(face.depthFail) > 7)
                throw std::invalid_argument("Invalid stencil face state.");
        std::set<uint32_t> bindings, locations;
        for (const auto& binding : s.vertexBindings)
            if (!bindings.insert(binding.binding).second || static_cast<unsigned>(binding.rate) > 1)
                throw std::invalid_argument("Invalid or duplicate vertex binding.");
        for (const auto& attribute : s.vertexAttributes)
            if (!locations.insert(attribute.location).second || !bindings.count(attribute.binding) || attribute.format == Format::Undefined)
                throw std::invalid_argument("Invalid vertex attribute location, binding or format.");
        for (const auto& blend : s.blends)
            if (static_cast<unsigned>(blend.sourceColor) > 14 || static_cast<unsigned>(blend.destinationColor) > 14 ||
                static_cast<unsigned>(blend.sourceAlpha) > 14 || static_cast<unsigned>(blend.destinationAlpha) > 14 ||
                static_cast<unsigned>(blend.colorOperation) > 4 || static_cast<unsigned>(blend.alphaOperation) > 4 || (blend.writeMask & ~0xfu))
                throw std::invalid_argument("Invalid blend state.");
        for (auto value : s.blendConstants) if (!std::isfinite(value)) throw std::invalid_argument("Invalid blend constant.");
        auto resource = CreateGraphicsPipelineInternal(p);
        if (!resource) throw std::runtime_error("Adapter returned an empty graphics pipeline.");
        auto& result = *resource; _resources.push_back(std::move(resource)); return result;
    }
}
