#pragma once
#include "../../Bifrost/Core/Shaders/ShaderPreparer.h"
class TestShaderPreparer final : public bifrost::ShaderPreparer
{
public:
    std::string lastFormat;
    bifrost::ShaderProperties Prepare(const bifrost::ShaderPreparationRequest& request) override
    {
        lastFormat = request.outputFormat;
        return {{static_cast<uint8_t>(request.stage)}, request.outputFormat};
    }
};
