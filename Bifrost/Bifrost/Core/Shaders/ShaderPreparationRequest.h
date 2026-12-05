#pragma once
#include "ShaderProperties.h"
#include "ShaderStageFlags.h"
#include <map>
namespace bifrost
{
    struct ShaderPreparationRequest
    {
        ShaderProperties input;
        std::string outputFormat;
        ShaderStageFlags stage = ShaderStageFlags::Compute;
        std::string entryPoint = "main";
        std::map<std::string, std::string> definitions;
    };
}
