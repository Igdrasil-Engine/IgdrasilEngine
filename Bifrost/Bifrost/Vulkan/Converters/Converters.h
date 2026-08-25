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
        static converters::ColorSpaceConverter ColorSpaceConverter;
        static converters::FormatConverter FormatConverter;
        static converters::PresentModeConverter PresentModeConverter;
        static converters::SurfaceTransformConverter SurfaceTransformConverter;
        static converters::ImageUsageConverter ImageUsageConverter;
        static converters::CompositeAlphaConverter CompositeAlphaConverter;
        static converters::QueueFamilyFlagsConverter QueueFamilyFlagsConverter;
    };
}
