#pragma once
#include "PrimitiveTopology.h"
#include "PolygonMode.h"
#include "CullMode.h"
#include "FrontFace.h"
#include "VertexBinding.h"
#include "VertexAttribute.h"
#include "ColorBlendAttachment.h"
#include "StencilFaceState.h"
#include "../Samplers/CompareOperation.h"
#include <vector>
#include <array>
namespace bifrost
{
    struct GraphicsPipelineState
    {
        std::vector<VertexBinding> vertexBindings;
        std::vector<VertexAttribute> vertexAttributes;
        PrimitiveTopology topology = PrimitiveTopology::TriangleList;
        bool primitiveRestart = false, rasterizerDiscard = false, depthClamp = false;
        PolygonMode polygonMode = PolygonMode::Fill;
        CullMode cullMode = CullMode::None;
        FrontFace frontFace = FrontFace::CounterClockwise;
        float lineWidth = 1;
        bool depthBias = false;
        float depthBiasConstant = 0, depthBiasClamp = 0, depthBiasSlope = 0;
        bool depthTest = false, depthWrite = false;
        CompareOperation depthCompare = CompareOperation::Less;
        bool stencilTest = false, depthBoundsTest = false;
        StencilFaceState stencilFront, stencilBack;
        float minDepthBounds = 0, maxDepthBounds = 1;
        uint32_t samples = 1;
        bool sampleShading = false;
        float minSampleShading = 1;
        bool alphaToCoverage = false, alphaToOne = false;
        std::vector<uint32_t> sampleMask;
        std::vector<Format> colorFormats;
        Format depthFormat = Format::Undefined, stencilFormat = Format::Undefined;
        std::vector<ColorBlendAttachment> blends; // Empty means disabled blending on every attachment.
        std::array<float, 4> blendConstants{};
    };
}
