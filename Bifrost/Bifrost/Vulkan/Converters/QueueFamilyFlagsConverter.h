#pragma once

#include <vulkan/vulkan.hpp>

#include "../../Core/PhysicalDevices/QueueFamilyProperties.h"
#include "../../Utils/Converters/Converter.h"

using namespace bifrost;
using namespace bifrost::utils;

namespace bifrost::vulkan::converters
{
    class QueueFamilyFlagsConverter : MultipleConverter<vk::QueueFlagBits, vk::QueueFlags, QueueFamilyFlags>
    {
    public:
        QueueFamilyFlags Convert(const vk::QueueFlagBits& from) override;
        vk::QueueFlagBits Convert(const QueueFamilyFlags& to) override;
        QueueFamilyFlags ConvertMultiple(const vk::QueueFlags& from) override;
        vk::QueueFlags ConvertMultiple(const QueueFamilyFlags& to) override;
    };
}
