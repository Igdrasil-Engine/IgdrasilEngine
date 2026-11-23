#pragma once
#include "AccessFlags.h"
#include "../Images/ImageLayout.h"
#include "../Images/ImageSubresourceRange.h"
namespace bifrost
{
    class Image;
    struct ImageMemoryBarrier
    {
        Image* image = nullptr;
        AccessFlags sourceAccess = AccessFlags::None, destinationAccess = AccessFlags::None;
        ImageLayout oldLayout = ImageLayout::Undefined, newLayout = ImageLayout::General;
        ImageSubresourceRange subresource;
        uint32_t sourceQueueFamily = UINT32_MAX, destinationQueueFamily = UINT32_MAX;
    };
}
