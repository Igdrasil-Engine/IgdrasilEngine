#pragma once
#include "../MaterialDescription.h"
#include <tuple>
namespace bifrost::forge::detail
{
    // Exact shader bytes and fixed state; textures and draw uniforms are independent.
    struct MaterialProgramKey
    {
        ShaderProperties vertex, fragment;
        bool depthTest, depthWrite, blend, instanced;
        DepthStencilSettings depthStencil;
        bool operator<(const MaterialProgramKey& other) const
        {
            return std::tie(vertex.codeFormat, vertex.code, fragment.codeFormat, fragment.code, depthTest, depthWrite, blend, instanced, depthStencil)
                < std::tie(other.vertex.codeFormat, other.vertex.code, other.fragment.codeFormat, other.fragment.code, other.depthTest, other.depthWrite, other.blend, other.instanced, other.depthStencil);
        }
    };
}
