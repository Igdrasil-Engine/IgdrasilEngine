#pragma once

#include "ShaderStageFlags.h"
#include "SpecializationConstant.h"
#include <string>
namespace bifrost
{
    class Shader;
    struct ShaderStage
    {
        Shader* shader = nullptr;
        ShaderStageFlags stage = ShaderStageFlags::Compute;
        std::string entryPoint = "main";
        std::vector<SpecializationConstant> specialization;
    };
}
