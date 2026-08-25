#include "SurfaceTransformConverter.h"

SurfaceTransformFlag vulkan::converters::SurfaceTransformConverter::Convert(const vk::SurfaceTransformFlagBitsKHR& from)
{
    switch (from)
    {
    case vk::SurfaceTransformFlagBitsKHR::eIdentity:
        return SurfaceTransformFlag::Identity;
    case vk::SurfaceTransformFlagBitsKHR::eRotate90:
        return SurfaceTransformFlag::Rotate90;
    case vk::SurfaceTransformFlagBitsKHR::eRotate180:
        return SurfaceTransformFlag::Rotate180;
    case vk::SurfaceTransformFlagBitsKHR::eRotate270:
        return SurfaceTransformFlag::Rotate270;
    case vk::SurfaceTransformFlagBitsKHR::eHorizontalMirror:
        return SurfaceTransformFlag::HorizontalMirror;
    case vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate90:
        return SurfaceTransformFlag::HorizontalMirrorRotate90;
    case vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate180:
        return SurfaceTransformFlag::HorizontalMirrorRotate180;
    case vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate270:
        return SurfaceTransformFlag::HorizontalMirrorRotate270;
    case vk::SurfaceTransformFlagBitsKHR::eInherit:
        return SurfaceTransformFlag::Inherit;
    }
    return static_cast<SurfaceTransformFlag>(0);
}

vk::SurfaceTransformFlagBitsKHR vulkan::converters::SurfaceTransformConverter::Convert(const SurfaceTransformFlag& to)
{
    switch (to)
    {
    case SurfaceTransformFlag::Identity:
        return vk::SurfaceTransformFlagBitsKHR::eIdentity;
    case SurfaceTransformFlag::Rotate90:
        return vk::SurfaceTransformFlagBitsKHR::eRotate90;
    case SurfaceTransformFlag::Rotate180:
        return vk::SurfaceTransformFlagBitsKHR::eRotate180;
    case SurfaceTransformFlag::Rotate270:
        return vk::SurfaceTransformFlagBitsKHR::eRotate270;
    case SurfaceTransformFlag::HorizontalMirror:
        return vk::SurfaceTransformFlagBitsKHR::eHorizontalMirror;
    case SurfaceTransformFlag::HorizontalMirrorRotate90:
        return vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate90;
    case SurfaceTransformFlag::HorizontalMirrorRotate180:
        return vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate180;
    case SurfaceTransformFlag::HorizontalMirrorRotate270:
        return vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate270;
    case SurfaceTransformFlag::Inherit:
        return vk::SurfaceTransformFlagBitsKHR::eInherit;
    }
    return vk::SurfaceTransformFlagBitsKHR::eIdentity;
}

SurfaceTransformFlag vulkan::converters::SurfaceTransformConverter::ConvertMultiple(
    const vk::SurfaceTransformFlagsKHR& from)
{
    auto surfaceTransformFlag = static_cast<SurfaceTransformFlag>(0);
    if ((from & vk::SurfaceTransformFlagBitsKHR::eIdentity) == vk::SurfaceTransformFlagBitsKHR::eIdentity)
        surfaceTransformFlag |= SurfaceTransformFlag::Identity;
    if ((from & vk::SurfaceTransformFlagBitsKHR::eRotate90) == vk::SurfaceTransformFlagBitsKHR::eRotate90)
        surfaceTransformFlag |= SurfaceTransformFlag::Rotate90;
    if ((from & vk::SurfaceTransformFlagBitsKHR::eRotate180) == vk::SurfaceTransformFlagBitsKHR::eRotate180)
        surfaceTransformFlag |= SurfaceTransformFlag::Rotate180;
    if ((from & vk::SurfaceTransformFlagBitsKHR::eRotate270) == vk::SurfaceTransformFlagBitsKHR::eRotate270)
        surfaceTransformFlag |= SurfaceTransformFlag::Rotate270;
    if ((from & vk::SurfaceTransformFlagBitsKHR::eHorizontalMirror) == vk::SurfaceTransformFlagBitsKHR::eHorizontalMirror)
        surfaceTransformFlag |= SurfaceTransformFlag::HorizontalMirror;
    if ((from & vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate90) == vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate90)
        surfaceTransformFlag |= SurfaceTransformFlag::HorizontalMirrorRotate90;
    if ((from & vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate180) == vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate180)
        surfaceTransformFlag |= SurfaceTransformFlag::HorizontalMirrorRotate180;
    if ((from & vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate270) == vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate270)
        surfaceTransformFlag |= SurfaceTransformFlag::HorizontalMirrorRotate270;
    if ((from & vk::SurfaceTransformFlagBitsKHR::eInherit) == vk::SurfaceTransformFlagBitsKHR::eInherit)
        surfaceTransformFlag |= SurfaceTransformFlag::Inherit;
    return surfaceTransformFlag;
}

vk::SurfaceTransformFlagsKHR vulkan::converters::SurfaceTransformConverter::ConvertMultiple(
    const SurfaceTransformFlag& to)
{
    auto surfaceTransformFlag = vk::SurfaceTransformFlagsKHR(0);
    if ((to & SurfaceTransformFlag::Identity) == SurfaceTransformFlag::Identity)
        surfaceTransformFlag |= vk::SurfaceTransformFlagBitsKHR::eIdentity;
    if ((to & SurfaceTransformFlag::Rotate90) == SurfaceTransformFlag::Rotate90)
        surfaceTransformFlag |= vk::SurfaceTransformFlagBitsKHR::eRotate90;
    if ((to & SurfaceTransformFlag::Rotate180) == SurfaceTransformFlag::Rotate180)
        surfaceTransformFlag |= vk::SurfaceTransformFlagBitsKHR::eRotate180;
    if ((to & SurfaceTransformFlag::Rotate270) == SurfaceTransformFlag::Rotate270)
        surfaceTransformFlag |= vk::SurfaceTransformFlagBitsKHR::eRotate270;
    if ((to & SurfaceTransformFlag::HorizontalMirror) == SurfaceTransformFlag::HorizontalMirror)
        surfaceTransformFlag |= vk::SurfaceTransformFlagBitsKHR::eHorizontalMirror;
    if ((to & SurfaceTransformFlag::HorizontalMirrorRotate90) == SurfaceTransformFlag::HorizontalMirrorRotate90)
        surfaceTransformFlag |= vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate90;
    if ((to & SurfaceTransformFlag::HorizontalMirrorRotate180) == SurfaceTransformFlag::HorizontalMirrorRotate180)
        surfaceTransformFlag |= vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate180;
    if ((to & SurfaceTransformFlag::HorizontalMirrorRotate270) == SurfaceTransformFlag::HorizontalMirrorRotate270)
        surfaceTransformFlag |= vk::SurfaceTransformFlagBitsKHR::eHorizontalMirrorRotate270;
    if ((to & SurfaceTransformFlag::Inherit) == SurfaceTransformFlag::Inherit)
        surfaceTransformFlag |= vk::SurfaceTransformFlagBitsKHR::eInherit;
    return surfaceTransformFlag;
}
