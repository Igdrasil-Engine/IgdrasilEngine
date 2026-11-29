#pragma once
#include "DeviceState.h"
namespace bifrost { class Shader; class GraphicsPipeline; }
namespace bifrost::forge::detail
{
    struct MaterialProgramState
    {
        std::shared_ptr<DeviceState> owner;
        Shader* vertex = nullptr;
        Shader* fragment = nullptr;
        bool depthTest = true, depthWrite = true, premultipliedAlphaBlend = false, instanced = false;
        DepthStencilSettings depthStencil;
        std::map<std::pair<Format,Format>, GraphicsPipeline*> pipelines;
        ~MaterialProgramState();
        GraphicsPipeline& Pipeline(Format format, Format depthFormat = Format::D32SfloatS8Uint);
    };
}
