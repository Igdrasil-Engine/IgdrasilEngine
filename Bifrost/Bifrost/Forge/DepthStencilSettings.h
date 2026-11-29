#pragma once
#include "../Core/Pipelines/StencilFaceState.h"
namespace bifrost::forge
{
    struct DepthStencilSettings
    {
        CompareOperation depthCompare = CompareOperation::Less;
        bool stencilTest = false, depthBoundsTest = false, usesDepthTexture = false;
        StencilFaceState front, back;
        float minDepthBounds = 0, maxDepthBounds = 1;
        bool operator<(const DepthStencilSettings& other) const
        { return std::tie(depthCompare,stencilTest,depthBoundsTest,usesDepthTexture,front,back,minDepthBounds,maxDepthBounds)
            < std::tie(other.depthCompare,other.stencilTest,other.depthBoundsTest,other.usesDepthTexture,other.front,other.back,other.minDepthBounds,other.maxDepthBounds); }
    };
}
