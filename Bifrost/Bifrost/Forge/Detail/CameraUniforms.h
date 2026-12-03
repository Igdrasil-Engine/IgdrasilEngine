#pragma once
#include "../RenderView.h"
#include <cmath>
#include <cstdint>
#include <stdexcept>
namespace bifrost::forge::detail
{
    struct alignas(16) CameraUniforms
    {
        Matrix4 projection, inverseProjection;
        static CameraUniforms From(const RenderView& view, uint32_t width, uint32_t height)
        {
            if (!width || !height) throw std::invalid_argument("Camera target dimensions must be positive.");
            CameraUniforms result{};
            auto& p = result.projection.values; p.fill(0);
            const auto f = 1.0f / std::tan(view.verticalFovRadians / 2.0f);
            p[0] = f * float(height) / float(width); p[5] = -f;
            p[10] = view.farPlane / (view.nearPlane - view.farPlane);
            p[11] = -1; p[14] = view.farPlane * view.nearPlane / (view.nearPlane - view.farPlane);
            auto& inverse = result.inverseProjection.values; inverse.fill(0);
            inverse[0] = 1.0f / p[0]; inverse[5] = 1.0f / p[5];
            inverse[11] = 1.0f / p[14]; inverse[14] = -1; inverse[15] = p[10] / p[14];
            for (float value : p) if (!std::isfinite(value)) throw std::invalid_argument("Camera settings produce a non-finite projection.");
            for (float value : inverse) if (!std::isfinite(value)) throw std::invalid_argument("Camera settings produce a non-finite inverse projection.");
            return result;
        }
    };
    static_assert(sizeof(CameraUniforms) == 128);
}
