#pragma once
#include "../Images/ImageSubresourceLayers.h"
#include "../Images/Offset3D.h"
#include "../Images/Extent3D.h"
namespace bifrost
{
    struct BufferImageCopyRegion
    {
        uint64_t bufferOffset = 0;
        uint32_t bufferRowLength = 0;
        uint32_t bufferImageHeight = 0;
        ImageSubresourceLayers imageSubresource;
        Offset3D imageOffset;
        Extent3D imageExtent;
    };
}
