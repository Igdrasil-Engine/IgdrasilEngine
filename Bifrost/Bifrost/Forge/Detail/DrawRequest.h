#pragma once
#include <array>
#include <vector>
#include "../Matrix4.h"
#include <memory>
namespace bifrost::forge::detail
{
    struct MeshState; struct MaterialState; struct TextureState; struct InstanceBufferState;
    struct DrawRequest
    {
        std::shared_ptr<MeshState> mesh;
        std::shared_ptr<MaterialState> material;
        std::shared_ptr<TextureState> texture;
        Matrix4 transform;
        std::array<float, 4> color;
        std::array<float, 4> uvTransform = {1,1,0,0};
        std::shared_ptr<InstanceBufferState> instances;
        uint32_t instanceCount = 0;
        std::shared_ptr<TextureState> depthTexture, idTexture;
        std::shared_ptr<const std::vector<uint8_t>> parameters;
        std::array<std::shared_ptr<TextureState>,8> textureParameters{};
        std::array<uint32_t,4> identity{};
    };
}
