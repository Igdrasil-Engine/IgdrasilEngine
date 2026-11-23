#include "CubeMatrices.h"
#include <cmath>
namespace cube
{
    CubeMatrices CubeMatrices::ForFrame(float seconds, float aspect)
    {
        const auto x = seconds * 0.47f, y = seconds * 0.73f;
        const auto cx = std::cos(x), sx = std::sin(x), cy = std::cos(y), sy = std::sin(y);
        const std::array<float, 16> rotateX = {1,0,0,0, 0,cx,sx,0, 0,-sx,cx,0, 0,0,0,1};
        const std::array<float, 16> rotateY = {cy,0,-sy,0, 0,1,0,0, sy,0,cy,0, 0,0,0,1};
        CubeMatrices result{};
        for (int column = 0; column < 4; ++column)
            for (int row = 0; row < 4; ++row)
                for (int k = 0; k < 4; ++k)
                    result.model[column * 4 + row] += rotateY[k * 4 + row] * rotateX[column * 4 + k];
        result.view = {1,0,0,0, 0,1,0,0, 0,0,1,0, 0,0,-5,1};
        const auto f = 1.0f / std::tan(50.0f * 3.14159265f / 360.0f);
        constexpr float nearPlane = 0.1f, farPlane = 100.0f;
        result.projection[0] = f / aspect;
        result.projection[5] = -f; // Bifrost's current Vulkan target uses downward framebuffer Y.
        result.projection[10] = farPlane / (nearPlane - farPlane);
        result.projection[11] = -1;
        result.projection[14] = farPlane * nearPlane / (nearPlane - farPlane);
        return result;
    }
}
