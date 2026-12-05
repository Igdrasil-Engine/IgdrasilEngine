#pragma once
#include "Matrix4.h"
namespace bifrost::forge
{
    /// Perspective camera; Forge updates projection aspect from the acquired target.
    struct RenderView
    {
        Matrix4 view;
        float verticalFovRadians = 0.8726646f, nearPlane = 0.1f, farPlane = 100.0f;
        std::array<float, 4> clearColor = {0.015f, 0.02f, 0.035f, 1};
    };
}
