#pragma once
#include "DescriptorType.h"
#include <cstdint>
namespace bifrost { struct DescriptorPoolSize { DescriptorType type = DescriptorType::UniformBuffer; uint32_t count = 0; }; }
