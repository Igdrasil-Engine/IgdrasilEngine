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
        std::array<float, 4> color = {1,1,1,1};
        Shader* vertex = nullptr;
        Shader* fragment = nullptr;
        bool depthTest = true, depthWrite = true;
        bool premultipliedAlphaBlend = false;
        bool instanced = false;
        std::map<Format, GraphicsPipeline*> pipelines;
        ~MaterialState();
        GraphicsPipeline& Pipeline(Format format);
    };
}
