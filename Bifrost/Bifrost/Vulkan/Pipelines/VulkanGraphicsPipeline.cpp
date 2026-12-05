#include "VulkanGraphicsPipeline.h"
#include "VulkanPipelineLayout.h"
#include "../Shaders/VulkanShaderStage.h"
#include "../LogicalDevices/VulkanLogicalDevice.h"
#include "../Converters/Converters.h"
#include "../Converters/PipelineConverters.h"
#include "../Resources/WaitForResourceIdle.h"
#include <cmath>
namespace bifrost::vulkan
{
    VulkanGraphicsPipeline::VulkanGraphicsPipeline(VulkanLogicalDevice& device, const GraphicsPipelineProperties& p)
        : GraphicsPipeline(device, *p.layout, p.state)
    {
        if (!device.IsFeatureEnabled("dynamicRendering")) throw std::logic_error("Vulkan graphics pipelines require dynamicRendering enabled.");
        const auto& physical = dynamic_cast<const VulkanPhysicalDevice&>(*device.getParent()).getInternal();
        const auto limits = physical.getProperties().limits; const auto& s = p.state;
        if ((s.depthClamp && !device.IsFeatureEnabled("depthClamp")) ||
            (s.depthBoundsTest && !device.IsFeatureEnabled("depthBounds")) ||
            (s.polygonMode != PolygonMode::Fill && !device.IsFeatureEnabled("fillModeNonSolid")) ||
            (s.lineWidth != 1 && !device.IsFeatureEnabled("wideLines")) ||
            (s.depthBiasClamp != 0 && !device.IsFeatureEnabled("depthBiasClamp")) ||
            (s.sampleShading && !device.IsFeatureEnabled("sampleRateShading")) ||
            (s.alphaToOne && !device.IsFeatureEnabled("alphaToOne")))
            throw std::logic_error("A requested rasterization/multisample feature was not enabled.");
        if (s.colorFormats.size() > limits.maxColorAttachments || s.vertexBindings.size() > limits.maxVertexInputBindings ||
            s.vertexAttributes.size() > limits.maxVertexInputAttributes || s.lineWidth < limits.lineWidthRange[0] || s.lineWidth > limits.lineWidthRange[1])
            throw std::invalid_argument("Graphics pipeline exceeds device limits.");
        std::vector<std::unique_ptr<VulkanShaderStage>> packed;
        std::vector<vk::PipelineShaderStageCreateInfo> stages;
        for (const auto& stage : p.stages) { packed.push_back(std::make_unique<VulkanShaderStage>(stage)); stages.push_back(packed.back()->getInfo()); }
        std::vector<vk::VertexInputBindingDescription> bindings;
        std::vector<vk::VertexInputAttributeDescription> attributes;
        for (const auto& b : s.vertexBindings)
        {
            if (b.binding >= limits.maxVertexInputBindings || b.stride > limits.maxVertexInputBindingStride)
                throw std::invalid_argument("Vertex binding exceeds device limits.");
            vk::VertexInputBindingDescription item{}; item.binding = b.binding; item.stride = b.stride;
            item.inputRate = b.rate == VertexInputRate::Vertex ? vk::VertexInputRate::eVertex : vk::VertexInputRate::eInstance; bindings.push_back(item);
        }
        for (const auto& a : s.vertexAttributes)
        {
            const auto format = Converters::FormatConverter.Convert(a.format);
            if (a.location >= limits.maxVertexInputAttributes || a.offset > limits.maxVertexInputAttributeOffset ||
                !(physical.getFormatProperties(format).bufferFeatures & vk::FormatFeatureFlagBits::eVertexBuffer))
                throw std::invalid_argument("Vertex attribute format or limits are unsupported.");
            vk::VertexInputAttributeDescription item{}; item.location = a.location; item.binding = a.binding; item.offset = a.offset; item.format = format; attributes.push_back(item);
        }
        vk::PipelineVertexInputStateCreateInfo vertex{};
        vertex.vertexBindingDescriptionCount = static_cast<uint32_t>(bindings.size()); vertex.pVertexBindingDescriptions = bindings.data();
        vertex.vertexAttributeDescriptionCount = static_cast<uint32_t>(attributes.size()); vertex.pVertexAttributeDescriptions = attributes.data();
        vk::PipelineInputAssemblyStateCreateInfo assembly{}; assembly.topology = PipelineNative(s.topology); assembly.primitiveRestartEnable = s.primitiveRestart;
        vk::PipelineViewportStateCreateInfo viewport{}; viewport.viewportCount = 1; viewport.scissorCount = 1;
        vk::PipelineRasterizationStateCreateInfo raster{};
        raster.depthClampEnable = s.depthClamp; raster.rasterizerDiscardEnable = s.rasterizerDiscard;
        raster.polygonMode = s.polygonMode == PolygonMode::Fill ? vk::PolygonMode::eFill : s.polygonMode == PolygonMode::Line ? vk::PolygonMode::eLine : vk::PolygonMode::ePoint;
        switch(s.cullMode) {
        case CullMode::None: break; case CullMode::Front: raster.cullMode = vk::CullModeFlagBits::eFront; break;
        case CullMode::Back: raster.cullMode = vk::CullModeFlagBits::eBack; break;
        case CullMode::FrontAndBack: raster.cullMode = vk::CullModeFlagBits::eFrontAndBack; break;
        }
        raster.frontFace = s.frontFace == FrontFace::Clockwise ? vk::FrontFace::eClockwise : vk::FrontFace::eCounterClockwise;
        raster.lineWidth = s.lineWidth; raster.depthBiasEnable = s.depthBias;
        raster.depthBiasConstantFactor = s.depthBiasConstant; raster.depthBiasClamp = s.depthBiasClamp; raster.depthBiasSlopeFactor = s.depthBiasSlope;
        vk::PipelineMultisampleStateCreateInfo multi{};
        multi.rasterizationSamples = static_cast<vk::SampleCountFlagBits>(s.samples); multi.sampleShadingEnable = s.sampleShading;
        multi.minSampleShading = s.minSampleShading; multi.pSampleMask = s.sampleMask.empty() ? nullptr : s.sampleMask.data();
        multi.alphaToCoverageEnable = s.alphaToCoverage; multi.alphaToOneEnable = s.alphaToOne;
        vk::PipelineDepthStencilStateCreateInfo depth{};
        depth.depthTestEnable = s.depthTest; depth.depthWriteEnable = s.depthWrite; depth.depthCompareOp = DescriptorNative(s.depthCompare);
        depth.stencilTestEnable = s.stencilTest; depth.depthBoundsTestEnable = s.depthBoundsTest;
        depth.minDepthBounds = s.minDepthBounds; depth.maxDepthBounds = s.maxDepthBounds;
        const auto stencilFace = [](const StencilFaceState& face)
        {
            vk::StencilOpState result{};
            result.failOp = static_cast<vk::StencilOp>(face.fail); result.passOp = static_cast<vk::StencilOp>(face.pass);
            result.depthFailOp = static_cast<vk::StencilOp>(face.depthFail); result.compareOp = DescriptorNative(face.compare);
            result.compareMask = face.readMask; result.writeMask = face.writeMask; result.reference = face.reference;
            return result;
        };
        depth.front = stencilFace(s.stencilFront); depth.back = stencilFace(s.stencilBack);
        std::vector<vk::Format> formats; std::vector<vk::PipelineColorBlendAttachmentState> blends;
        for (size_t i = 0; i < s.colorFormats.size(); ++i)
        {
            const auto format = Converters::FormatConverter.Convert(s.colorFormats[i]); const auto features = physical.getFormatProperties(format).optimalTilingFeatures;
            const auto b = s.blends.empty() ? ColorBlendAttachment{} : s.blends[i];
            if (format != vk::Format::eUndefined && (!(features & vk::FormatFeatureFlagBits::eColorAttachment) || (b.enable && !(features & vk::FormatFeatureFlagBits::eColorAttachmentBlend))))
                throw std::invalid_argument("Color format does not support requested attachment/blend usage.");
            formats.push_back(format); vk::PipelineColorBlendAttachmentState item{};
            item.blendEnable = b.enable; item.srcColorBlendFactor = PipelineNative(b.sourceColor); item.dstColorBlendFactor = PipelineNative(b.destinationColor);
            item.colorBlendOp = PipelineNative(b.colorOperation); item.srcAlphaBlendFactor = PipelineNative(b.sourceAlpha);
            item.dstAlphaBlendFactor = PipelineNative(b.destinationAlpha); item.alphaBlendOp = PipelineNative(b.alphaOperation);
            if (b.writeMask & 1) item.colorWriteMask |= vk::ColorComponentFlagBits::eR;
            if (b.writeMask & 2) item.colorWriteMask |= vk::ColorComponentFlagBits::eG;
            if (b.writeMask & 4) item.colorWriteMask |= vk::ColorComponentFlagBits::eB;
            if (b.writeMask & 8) item.colorWriteMask |= vk::ColorComponentFlagBits::eA;
            if (!blends.empty() && !device.IsFeatureEnabled("independentBlend") && item != blends.front())
                throw std::logic_error("Different per-attachment blending requires independentBlend.");
            blends.push_back(item);
        }
        vk::PipelineColorBlendStateCreateInfo blendState{};
        blendState.attachmentCount = static_cast<uint32_t>(blends.size()); blendState.pAttachments = blends.data();
        for (size_t i = 0; i < 4; ++i) blendState.blendConstants[i] = s.blendConstants[i];
        vk::DynamicState dynamicStates[] = {vk::DynamicState::eViewport, vk::DynamicState::eScissor};
        vk::PipelineDynamicStateCreateInfo dynamic{}; dynamic.dynamicStateCount = 2; dynamic.pDynamicStates = dynamicStates;
        vk::PipelineRenderingCreateInfo rendering{};
        rendering.colorAttachmentCount = static_cast<uint32_t>(formats.size()); rendering.pColorAttachmentFormats = formats.data();
        rendering.depthAttachmentFormat = Converters::FormatConverter.Convert(s.depthFormat);
        rendering.stencilAttachmentFormat = Converters::FormatConverter.Convert(s.stencilFormat);
        for (auto format : {rendering.depthAttachmentFormat, rendering.stencilAttachmentFormat})
            if (format != vk::Format::eUndefined && !(physical.getFormatProperties(format).optimalTilingFeatures & vk::FormatFeatureFlagBits::eDepthStencilAttachment))
                throw std::invalid_argument("Invalid depth/stencil attachment format.");
        if (s.depthFormat != Format::Undefined && s.stencilFormat != Format::Undefined && s.depthFormat != s.stencilFormat)
            throw std::invalid_argument("Depth/stencil formats must match when both are used.");
        vk::GraphicsPipelineCreateInfo info{};
        info.pNext = &rendering; info.stageCount = static_cast<uint32_t>(stages.size()); info.pStages = stages.data();
        info.pVertexInputState = &vertex; info.pInputAssemblyState = &assembly; info.pViewportState = &viewport;
        info.pRasterizationState = &raster; info.pMultisampleState = &multi; info.pColorBlendState = &blendState; info.pDynamicState = &dynamic;
        if (s.depthFormat != Format::Undefined || s.stencilFormat != Format::Undefined) info.pDepthStencilState = &depth;
        info.layout = *dynamic_cast<VulkanPipelineLayout&>(*p.layout).getInternal();
        _pipeline = vk::raii::Pipeline(device.getInternal(), nullptr, info);
    }
    VulkanGraphicsPipeline::~VulkanGraphicsPipeline() { Release(); }
    void VulkanGraphicsPipeline::Release()
    {
        if (getIsReleased()) return;
        WaitForResourceIdle(getDevice()); ReleaseDependents(); _pipeline.clear(); DeviceResource::Release();
    }
}
