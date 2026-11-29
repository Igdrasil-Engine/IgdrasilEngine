#pragma once
#include "../Core/Shaders/ShaderProperties.h"
#include "DepthStencilSettings.h"
namespace bifrost::forge
{
    /// Vertex attributes 0/1/2 = position/UV/normal. Set 0: binding 0 matrices+tint; binding 1 combined texture/sampler.
    struct MaterialDescription
    {
        ShaderProperties vertexShader, fragmentShader;
        bool depthTest = true, depthWrite = true;
        bool premultipliedAlphaBlend = false;
        bool instanced = false;
        DepthStencilSettings depthStencil;
    };
}
