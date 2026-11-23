#pragma once
#include "../Matrix4.h"
#include <cstddef>
namespace bifrost::forge::detail
{
    struct alignas(16) FrameUniforms { Matrix4 model, view, projection; std::array<float, 4> color; };
    static_assert(sizeof(FrameUniforms) == 208);
    static_assert(offsetof(FrameUniforms, view) == 64 && offsetof(FrameUniforms, projection) == 128 && offsetof(FrameUniforms, color) == 192);
}
