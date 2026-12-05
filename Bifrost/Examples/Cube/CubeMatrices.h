#pragma once
#include <array>
namespace cube
{
    // Column-major std140 data: three mat4 values at offsets 0, 64 and 128.
    struct alignas(16) CubeMatrices
    {
        std::array<float, 16> model, view, projection;
        static CubeMatrices ForFrame(float seconds, float aspect);
    };
    static_assert(sizeof(CubeMatrices) == 192, "Uniform layout must match the shader's std140 block.");
}
