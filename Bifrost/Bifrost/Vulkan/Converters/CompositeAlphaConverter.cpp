#include "CompositeAlphaConverter.h"

CompositeAlphaFlag vulkan::converters::CompositeAlphaConverter::Convert(const vk::CompositeAlphaFlagBitsKHR& from)
{
    switch (from)
    {
    case vk::CompositeAlphaFlagBitsKHR::eOpaque:
        return CompositeAlphaFlag::Opaque;
    case vk::CompositeAlphaFlagBitsKHR::ePreMultiplied:
        return CompositeAlphaFlag::PreMultiplied;
    case vk::CompositeAlphaFlagBitsKHR::ePostMultiplied:
        return CompositeAlphaFlag::PostMultiplied;
    case vk::CompositeAlphaFlagBitsKHR::eInherit:
        return CompositeAlphaFlag::Inherit;
    }
    return CompositeAlphaFlag::Opaque;
}

vk::CompositeAlphaFlagBitsKHR vulkan::converters::CompositeAlphaConverter::Convert(const CompositeAlphaFlag& to)
{
    switch (to)
    {
    case CompositeAlphaFlag::Opaque:
        return vk::CompositeAlphaFlagBitsKHR::eOpaque;
    case CompositeAlphaFlag::PreMultiplied:
        return vk::CompositeAlphaFlagBitsKHR::ePreMultiplied;
    case CompositeAlphaFlag::PostMultiplied:
        return vk::CompositeAlphaFlagBitsKHR::ePostMultiplied;
    case CompositeAlphaFlag::Inherit:
        return vk::CompositeAlphaFlagBitsKHR::eInherit;
    }
    return vk::CompositeAlphaFlagBitsKHR::eOpaque;
}

CompositeAlphaFlag vulkan::converters::CompositeAlphaConverter::ConvertMultiple(
    const vk::Flags<vk::CompositeAlphaFlagBitsKHR>& supportedCompositeAlpha)
{
    auto compositeAlphaFlags = static_cast<CompositeAlphaFlag>(0);
    if ((supportedCompositeAlpha & vk::CompositeAlphaFlagBitsKHR::eOpaque) == vk::CompositeAlphaFlagBitsKHR::eOpaque)
        compositeAlphaFlags |= CompositeAlphaFlag::Opaque;
    if ((supportedCompositeAlpha & vk::CompositeAlphaFlagBitsKHR::eInherit) == vk::CompositeAlphaFlagBitsKHR::eInherit)
        compositeAlphaFlags |= CompositeAlphaFlag::Inherit;
    if ((supportedCompositeAlpha & vk::CompositeAlphaFlagBitsKHR::ePostMultiplied) == vk::CompositeAlphaFlagBitsKHR::ePostMultiplied)
        compositeAlphaFlags |= CompositeAlphaFlag::PostMultiplied;
    if ((supportedCompositeAlpha & vk::CompositeAlphaFlagBitsKHR::ePreMultiplied) == vk::CompositeAlphaFlagBitsKHR::ePreMultiplied)
        compositeAlphaFlags |= CompositeAlphaFlag::PreMultiplied;
    return compositeAlphaFlags;
}

vk::Flags<vk::CompositeAlphaFlagBitsKHR> vulkan::converters::CompositeAlphaConverter::ConvertMultiple(
    const CompositeAlphaFlag& compositeAlphaFlags)
{
    auto supportedCompositeAlpha = vk::Flags<vk::CompositeAlphaFlagBitsKHR>(0);
    if ((compositeAlphaFlags & CompositeAlphaFlag::Opaque) == CompositeAlphaFlag::Opaque)
        supportedCompositeAlpha |= vk::CompositeAlphaFlagBitsKHR::eOpaque;
    if ((compositeAlphaFlags & CompositeAlphaFlag::Inherit) == CompositeAlphaFlag::Inherit)
        supportedCompositeAlpha |= vk::CompositeAlphaFlagBitsKHR::eInherit;
    if ((compositeAlphaFlags & CompositeAlphaFlag::PostMultiplied) == CompositeAlphaFlag::PostMultiplied)
        supportedCompositeAlpha |= vk::CompositeAlphaFlagBitsKHR::ePostMultiplied;
    if ((compositeAlphaFlags & CompositeAlphaFlag::PreMultiplied) == CompositeAlphaFlag::PreMultiplied)
        supportedCompositeAlpha |= vk::CompositeAlphaFlagBitsKHR::ePreMultiplied;
    return supportedCompositeAlpha;
}
