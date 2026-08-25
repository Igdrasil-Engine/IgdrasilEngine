#pragma once

#include <vulkan/vulkan.hpp>

#include "../../Core/Window/Backend/BackendWindowData.h"
#include "../../Utils/Converters/Converter.h"

using namespace bifrost;
using namespace bifrost::utils;

namespace bifrost::vulkan::converters
{
    class CompositeAlphaConverter : MultipleConverter<vk::CompositeAlphaFlagBitsKHR, vk::CompositeAlphaFlagsKHR, CompositeAlphaFlag>
    {
    public:
        CompositeAlphaFlag Convert(const vk::CompositeAlphaFlagBitsKHR& from) override;
        vk::CompositeAlphaFlagBitsKHR Convert(const CompositeAlphaFlag& to) override;
        CompositeAlphaFlag ConvertMultiple(const vk::Flags<vk::CompositeAlphaFlagBitsKHR>& from) override;
        vk::Flags<vk::CompositeAlphaFlagBitsKHR> ConvertMultiple(const CompositeAlphaFlag& to) override;
    };
}
