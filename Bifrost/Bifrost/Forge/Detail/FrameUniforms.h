#pragma once
#include "../Matrix4.h"
#include "CameraUniforms.h"
#include <cstddef>
namespace bifrost::forge::detail
{
    // uvTransform = scale.xy, offset.zw. Existing Forge shaders can omit this trailing field.
    struct alignas(16) FrameUniforms { Matrix4 model, view, projection; std::array<float, 4> color, uvTransform; std::array<uint32_t,4> identity{}; CameraUniforms camera; };
    static_assert(sizeof(FrameUniforms) == 368);
    static_assert(offsetof(FrameUniforms, view) == 64 && offsetof(FrameUniforms, projection) == 128 &&
        offsetof(FrameUniforms, color) == 192 && offsetof(FrameUniforms, uvTransform) == 208 && offsetof(FrameUniforms,identity) == 224 && offsetof(FrameUniforms,camera) == 240);
}
