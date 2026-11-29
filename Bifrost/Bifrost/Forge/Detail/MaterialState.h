#pragma once
#include "TextureState.h"
#include <array>
namespace bifrost { class Shader; class GraphicsPipeline; }
namespace bifrost::forge::detail
{
    struct MaterialState
    {
        std::shared_ptr<DeviceState> owner;
        std::shared_ptr<TextureState> texture;
        std::shared_ptr<TextureState> depthTexture;
        std::array<float, 4> color = {1,1,1,1};
        std::shared_ptr<MaterialProgramState> program;
        bool instanced = false;
        ~MaterialState();
        GraphicsPipeline& Pipeline(Format format, Format depthFormat = Format::D32SfloatS8Uint);
    };
}
