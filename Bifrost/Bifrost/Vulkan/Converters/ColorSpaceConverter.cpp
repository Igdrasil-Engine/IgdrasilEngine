#include "ColorSpaceConverter.h"

bifrost::ColorSpace vulkan::converters::ColorSpaceConverter::Convert(const vk::ColorSpaceKHR& from)
{
    
    switch (from)
    {
    case vk::ColorSpaceKHR::eSrgbNonlinear:
        return ColorSpace::SrgbNonlinear;
    case vk::ColorSpaceKHR::eDisplayP3NonlinearEXT:
        return ColorSpace::DisplayP3NonlinearEXT;
    case vk::ColorSpaceKHR::eExtendedSrgbLinearEXT:
        return ColorSpace::ExtendedSrgbLinearEXT;
        // case vk::ColorSpaceKHR::eDisplayP3LinearEXT:
        //     return ColorSpace::DisplayP3LinearEXT;
    case vk::ColorSpaceKHR::eDciP3LinearEXT:
        return ColorSpace::DciP3LinearEXT;
    case vk::ColorSpaceKHR::eDciP3NonlinearEXT:
        return ColorSpace::DciP3NonlinearEXT;
    case vk::ColorSpaceKHR::eBt709LinearEXT:
        return ColorSpace::Bt709LinearEXT;
    case vk::ColorSpaceKHR::eBt709NonlinearEXT:
        return ColorSpace::Bt709NonlinearEXT;
    case vk::ColorSpaceKHR::eBt2020LinearEXT:
        return ColorSpace::Bt2020LinearEXT;
    case vk::ColorSpaceKHR::eHdr10St2084EXT:
        return ColorSpace::Hdr10St2084EXT;
    case vk::ColorSpaceKHR::eHdr10HlgEXT:
        return ColorSpace::Hdr10HlgEXT;
    case vk::ColorSpaceKHR::eAdobergbLinearEXT:
        return ColorSpace::AdobergbLinearEXT;
    case vk::ColorSpaceKHR::eAdobergbNonlinearEXT:
        return ColorSpace::AdobergbNonlinearEXT;
    case vk::ColorSpaceKHR::ePassThroughEXT:
        return ColorSpace::PassThroughEXT;
    case vk::ColorSpaceKHR::eExtendedSrgbNonlinearEXT:
        return ColorSpace::ExtendedSrgbNonlinearEXT;
    case vk::ColorSpaceKHR::eDisplayNativeAMD:
        return ColorSpace::DisplayNativeAMD;
        // case vk::ColorSpaceKHR::eDolbyvisionEXT:
        //     return ColorSpace::DolbyvisionEXT;
    }
    return ColorSpace::Unknown;
}

vk::ColorSpaceKHR vulkan::converters::ColorSpaceConverter::Convert(const ColorSpace& to)
{
    switch (to)
    {
    case ColorSpace::SrgbNonlinear:
        return vk::ColorSpaceKHR::eSrgbNonlinear;
    case ColorSpace::DisplayP3NonlinearEXT:
        return vk::ColorSpaceKHR::eDisplayP3NonlinearEXT;
    case ColorSpace::ExtendedSrgbLinearEXT:
        return vk::ColorSpaceKHR::eExtendedSrgbLinearEXT;
    case ColorSpace::DciP3LinearEXT:
        return vk::ColorSpaceKHR::eDciP3LinearEXT;
    case ColorSpace::DciP3NonlinearEXT:
        return vk::ColorSpaceKHR::eDciP3NonlinearEXT;
    case ColorSpace::Bt709LinearEXT:
        return vk::ColorSpaceKHR::eBt709LinearEXT;
    case ColorSpace::Bt709NonlinearEXT:
        return vk::ColorSpaceKHR::eBt709NonlinearEXT;
    case ColorSpace::Bt2020LinearEXT:
        return vk::ColorSpaceKHR::eBt2020LinearEXT;
    case ColorSpace::Hdr10St2084EXT:
        return vk::ColorSpaceKHR::eHdr10St2084EXT;
    case ColorSpace::Hdr10HlgEXT:
        return vk::ColorSpaceKHR::eHdr10HlgEXT;
    case ColorSpace::AdobergbLinearEXT:
        return vk::ColorSpaceKHR::eAdobergbLinearEXT;
    case ColorSpace::AdobergbNonlinearEXT:
        return vk::ColorSpaceKHR::eAdobergbNonlinearEXT;
    case ColorSpace::PassThroughEXT:
        return vk::ColorSpaceKHR::ePassThroughEXT;
    case ColorSpace::ExtendedSrgbNonlinearEXT:
        return vk::ColorSpaceKHR::eExtendedSrgbNonlinearEXT;
    case ColorSpace::DisplayNativeAMD:
        return vk::ColorSpaceKHR::eDisplayNativeAMD;
    case ColorSpace::Unknown:
        break;
    }
    return vk::ColorSpaceKHR::eSrgbNonlinear;
}
