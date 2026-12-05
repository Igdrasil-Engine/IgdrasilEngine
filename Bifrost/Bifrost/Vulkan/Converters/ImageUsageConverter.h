#pragma once

#include <vulkan/vulkan.hpp>

#include "../../Core/Window/Backend/BackendWindowData.h"
#include "../../Utils/Converters/Converter.h"

using namespace bifrost;
using namespace bifrost::utils;

namespace bifrost::vulkan::converters
{
    class ImageUsageConverter : MultipleConverter<vk::ImageUsageFlagBits, vk::ImageUsageFlags, ImageUsageFlags>
    {
    public:
        ImageUsageFlags Convert(const vk::ImageUsageFlagBits& from) override;
        vk::ImageUsageFlagBits Convert(const ImageUsageFlags& to) override;
        ImageUsageFlags ConvertMultiple(const vk::Flags<vk::ImageUsageFlagBits>& from) override;
        vk::Flags<vk::ImageUsageFlagBits> ConvertMultiple(const ImageUsageFlags& to) override;
    };
}
