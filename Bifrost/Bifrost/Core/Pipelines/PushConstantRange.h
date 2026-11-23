#pragma once
#include "../Shaders/ShaderStageFlags.h"
namespace bifrost { struct PushConstantRange { ShaderStageFlags stages = ShaderStageFlags::None; uint32_t offset = 0, size = 0; }; }
