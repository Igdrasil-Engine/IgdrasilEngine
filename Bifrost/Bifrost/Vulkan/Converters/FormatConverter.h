#pragma once

#include <vulkan/vulkan.hpp>

#include "../../Core/Window/Backend/BackendWindowData.h"
#include "../../Utils/Converters/Converter.h"

using namespace bifrost;
using namespace bifrost::utils;

namespace bifrost::vulkan::converters
{
    class FormatConverter : Converter<vk::Format, Format>
    {
    public:
        Format Convert(const vk::Format& from) override;
        vk::Format Convert(const Format& to) override;
    };
}
