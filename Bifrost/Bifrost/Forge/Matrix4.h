#pragma once
#include <array>
namespace bifrost::forge
{
    /// Column-major matrix, matching GLSL mat4 storage.
    struct Matrix4 { std::array<float, 16> values = {1,0,0,0, 0,1,0,0, 0,0,1,0, 0,0,0,1}; };
}
