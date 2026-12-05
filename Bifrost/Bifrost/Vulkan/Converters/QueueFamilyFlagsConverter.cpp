#include "QueueFamilyFlagsConverter.h"

QueueFamilyFlags vulkan::converters::QueueFamilyFlagsConverter::Convert(const vk::QueueFlagBits& from)
{
    switch (from)
    {
    case vk::QueueFlagBits::eGraphics:
        return QueueFamilyFlags::Graphics;
    case vk::QueueFlagBits::eCompute:
        return QueueFamilyFlags::Compute;
    case vk::QueueFlagBits::eTransfer:
        return QueueFamilyFlags::Transfer;
    case vk::QueueFlagBits::eSparseBinding:
        return QueueFamilyFlags::SparseBinding;
    case vk::QueueFlagBits::eProtected:
        return QueueFamilyFlags::Protected;
    case vk::QueueFlagBits::eVideoDecodeKHR:
        return QueueFamilyFlags::VideoDecode;
    case vk::QueueFlagBits::eVideoEncodeKHR:
        return QueueFamilyFlags::VideoEncode;
    case vk::QueueFlagBits::eOpticalFlowNV:
        return QueueFamilyFlags::OpticalFlow;
    case vk::QueueFlagBits::eDataGraphARM:
        return QueueFamilyFlags::DataGraph;
    }
    return QueueFamilyFlags::Graphics;
}

vk::QueueFlagBits vulkan::converters::QueueFamilyFlagsConverter::Convert(const QueueFamilyFlags& to)
{
    switch (to)
    {
    case QueueFamilyFlags::Graphics:
        return vk::QueueFlagBits::eGraphics;
    case QueueFamilyFlags::Compute:
        return vk::QueueFlagBits::eCompute;
    case QueueFamilyFlags::Transfer:
        return vk::QueueFlagBits::eTransfer;
    case QueueFamilyFlags::SparseBinding:
        return vk::QueueFlagBits::eSparseBinding;
    case QueueFamilyFlags::Protected:
        return vk::QueueFlagBits::eProtected;
    case QueueFamilyFlags::VideoDecode:
        return vk::QueueFlagBits::eVideoDecodeKHR;
    case QueueFamilyFlags::VideoEncode:
        return vk::QueueFlagBits::eVideoEncodeKHR;
    case QueueFamilyFlags::OpticalFlow:
        return vk::QueueFlagBits::eOpticalFlowNV;
    case QueueFamilyFlags::DataGraph:
        return vk::QueueFlagBits::eDataGraphARM;
    }
    return vk::QueueFlagBits::eGraphics;
}

QueueFamilyFlags vulkan::converters::QueueFamilyFlagsConverter::ConvertMultiple(const vk::QueueFlags& from)
{
    auto queueFlags = static_cast<QueueFamilyFlags>(0);
    if ((from & vk::QueueFlagBits::eGraphics) == vk::QueueFlagBits::eGraphics) queueFlags |= QueueFamilyFlags::Graphics;
    if ((from & vk::QueueFlagBits::eCompute) == vk::QueueFlagBits::eCompute) queueFlags |= QueueFamilyFlags::Compute;
    if ((from & vk::QueueFlagBits::eTransfer) == vk::QueueFlagBits::eTransfer) queueFlags |= QueueFamilyFlags::Transfer;
    if ((from & vk::QueueFlagBits::eSparseBinding) == vk::QueueFlagBits::eSparseBinding) queueFlags |= QueueFamilyFlags::SparseBinding;
    if ((from & vk::QueueFlagBits::eProtected) == vk::QueueFlagBits::eProtected) queueFlags |= QueueFamilyFlags::Protected;
    if ((from & vk::QueueFlagBits::eVideoDecodeKHR) == vk::QueueFlagBits::eVideoDecodeKHR) queueFlags |= QueueFamilyFlags::VideoDecode;
    if ((from & vk::QueueFlagBits::eVideoEncodeKHR) == vk::QueueFlagBits::eVideoEncodeKHR) queueFlags |= QueueFamilyFlags::VideoEncode;
    if ((from & vk::QueueFlagBits::eOpticalFlowNV) == vk::QueueFlagBits::eOpticalFlowNV) queueFlags |= QueueFamilyFlags::OpticalFlow;
    if ((from & vk::QueueFlagBits::eDataGraphARM) == vk::QueueFlagBits::eDataGraphARM) queueFlags |= QueueFamilyFlags::DataGraph;
    return queueFlags;
}

vk::QueueFlags vulkan::converters::QueueFamilyFlagsConverter::ConvertMultiple(const QueueFamilyFlags& to)
{
    auto queueFlags = vk::QueueFlags(0);
    if ((to & QueueFamilyFlags::Graphics) == QueueFamilyFlags::Graphics) queueFlags |= vk::QueueFlagBits::eGraphics;
    if ((to & QueueFamilyFlags::Compute) == QueueFamilyFlags::Compute) queueFlags |= vk::QueueFlagBits::eCompute;
    if ((to & QueueFamilyFlags::Transfer) == QueueFamilyFlags::Transfer) queueFlags |= vk::QueueFlagBits::eTransfer;
    if ((to & QueueFamilyFlags::SparseBinding) == QueueFamilyFlags::SparseBinding) queueFlags |= vk::QueueFlagBits::eSparseBinding;
    if ((to & QueueFamilyFlags::Protected) == QueueFamilyFlags::Protected) queueFlags |= vk::QueueFlagBits::eProtected;
    if ((to & QueueFamilyFlags::VideoDecode) == QueueFamilyFlags::VideoDecode) queueFlags |= vk::QueueFlagBits::eVideoDecodeKHR;
    if ((to & QueueFamilyFlags::VideoEncode) == QueueFamilyFlags::VideoEncode) queueFlags |= vk::QueueFlagBits::eVideoEncodeKHR;
    if ((to & QueueFamilyFlags::OpticalFlow) == QueueFamilyFlags::OpticalFlow) queueFlags |= vk::QueueFlagBits::eOpticalFlowNV;
    if ((to & QueueFamilyFlags::DataGraph) == QueueFamilyFlags::DataGraph) queueFlags |= vk::QueueFlagBits::eDataGraphARM;
    return queueFlags;
}
