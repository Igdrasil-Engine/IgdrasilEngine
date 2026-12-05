#pragma once

#include <vulkan/vulkan.hpp>

#include "../../Core/Window/Backend/BackendWindowData.h"
#include "../../Utils/Converters/Converter.h"

using namespace bifrost;
using namespace bifrost::utils;

namespace bifrost::vulkan::converters
{
    class ColorSpaceConverter : Converter<vk::ColorSpaceKHR, ColorSpace>
    {
    public:
        ColorSpace Convert(const vk::ColorSpaceKHR& from) override;
        vk::ColorSpaceKHR Convert(const ColorSpace& to) override;
    };
}
