#pragma once

#include <vulkan/vulkan.hpp>

#include "../../Core/Window/Backend/BackendWindowData.h"
#include "../../Utils/Converters/Converter.h"

using namespace bifrost;
using namespace bifrost::utils;

namespace bifrost::vulkan::converters
{
    class SurfaceTransformConverter : MultipleConverter<vk::SurfaceTransformFlagBitsKHR, vk::SurfaceTransformFlagsKHR, SurfaceTransformFlag>
    {
    public:
        SurfaceTransformFlag Convert(const vk::SurfaceTransformFlagBitsKHR& from) override;
        vk::SurfaceTransformFlagBitsKHR Convert(const SurfaceTransformFlag& to) override;
        SurfaceTransformFlag ConvertMultiple(const vk::SurfaceTransformFlagsKHR& from) override;
        vk::SurfaceTransformFlagsKHR ConvertMultiple(const SurfaceTransformFlag& to) override;
    };
}
