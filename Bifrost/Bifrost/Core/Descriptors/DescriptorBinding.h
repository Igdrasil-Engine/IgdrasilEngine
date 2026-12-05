#pragma once
#include "DescriptorType.h"
#include "../Shaders/ShaderStageFlags.h"
namespace bifrost
{
    struct DescriptorBinding
    {
        uint32_t binding = 0;
        DescriptorType type = DescriptorType::UniformBuffer;
        uint32_t count = 1;
        ShaderStageFlags stages = ShaderStageFlags::All;
    };
}
