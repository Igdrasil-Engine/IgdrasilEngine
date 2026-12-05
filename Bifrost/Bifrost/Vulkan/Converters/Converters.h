#pragma once
#include "ColorSpaceConverter.h"
#include "FormatConverter.h"
#include "ImageUsageConverter.h"
#include "PresentModeConverter.h"
#include "SurfaceTransformConverter.h"
#include "CompositeAlphaConverter.h"
#include "QueueFamilyFlagsConverter.h"


namespace bifrost::vulkan
{
    class Converters
    {
    private:
        Converters() = delete;
    public:
        inline static converters::ColorSpaceConverter ColorSpaceConverter;
        inline static converters::FormatConverter FormatConverter;
        inline static converters::PresentModeConverter PresentModeConverter;
        inline static converters::SurfaceTransformConverter SurfaceTransformConverter;
        inline static converters::ImageUsageConverter ImageUsageConverter;
        inline static converters::CompositeAlphaConverter CompositeAlphaConverter;
        inline static converters::QueueFamilyFlagsConverter QueueFamilyFlagsConverter;
    };
}
