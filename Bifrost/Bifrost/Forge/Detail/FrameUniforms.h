#pragma once
#include "../Matrix4.h"
#include <cstddef>
namespace bifrost::forge::detail
{
    // uvTransform = scale.xy, offset.zw. Existing Forge shaders can omit this trailing field.
    struct alignas(16) FrameUniforms { Matrix4 model, view, projection; std::array<float, 4> color, uvTransform; };
    static_assert(sizeof(FrameUniforms) == 224);
    static_assert(offsetof(FrameUniforms, view) == 64 && offsetof(FrameUniforms, projection) == 128 &&
        offsetof(FrameUniforms, color) == 192 && offsetof(FrameUniforms, uvTransform) == 208);
}
