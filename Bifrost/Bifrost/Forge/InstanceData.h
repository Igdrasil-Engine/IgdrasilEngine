#pragma once
#include "Matrix4.h"
#include <array>
namespace bifrost::forge
{
    /// Per-instance transform, tint and atlas transform. Kept 16-byte aligned for vertex attributes.
    struct alignas(16) InstanceData { Matrix4 model; std::array<float, 4> color = {1,1,1,1}; std::array<float, 4> uvTransform = {1,1,0,0}; std::array<uint32_t,4> identity{}; };
    static_assert(sizeof(InstanceData) == 112 && offsetof(InstanceData,identity) == 96);
}
