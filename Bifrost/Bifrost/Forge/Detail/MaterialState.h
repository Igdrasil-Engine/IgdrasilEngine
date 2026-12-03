#pragma once
#include <array>
#include <vector>
#include "TextureState.h"
#include <array>
namespace bifrost { class Shader; class GraphicsPipeline; }
namespace bifrost::forge::detail
{
    struct MaterialState
    {
        std::shared_ptr<DeviceState> owner;
        std::shared_ptr<const std::vector<uint8_t>> parameters;
        std::array<std::shared_ptr<TextureState>,8> textureParameters{};
        std::shared_ptr<TextureState> texture, fallback;
        std::shared_ptr<TextureState> depthTexture, idTexture;
        std::array<float, 4> color = {1,1,1,1};
        std::shared_ptr<MaterialProgramState> program;
        bool instanced = false;
        ~MaterialState();
        GraphicsPipeline& Pipeline(Format format, Format depthFormat = Format::D32SfloatS8Uint);
        GraphicsPipeline& Pipeline(const std::vector<Format>& formats, Format depthFormat, uint32_t samples);
    };
}
