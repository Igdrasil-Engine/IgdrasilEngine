#pragma once

#include <vulkan/vulkan.hpp>

#include "../../Core/Window/Backend/BackendWindowData.h"
#include "../../Utils/Converters/Converter.h"

using namespace bifrost;
using namespace bifrost::utils;

namespace bifrost::vulkan::converters
{
    class PresentModeConverter : Converter<vk::PresentModeKHR, PresentMode>
    {
    public:
        PresentMode Convert(const vk::PresentModeKHR& from) override;
        vk::PresentModeKHR Convert(const PresentMode& to) override;
    };
}