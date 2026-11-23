#pragma once
#include "../Images/ImageSubresourceLayers.h"
#include "../Images/Offset3D.h"
#include "../Images/Extent3D.h"
namespace bifrost
{
    struct ImageCopyRegion
    {
        ImageSubresourceLayers sourceSubresource;
        Offset3D sourceOffset;
        ImageSubresourceLayers destinationSubresource;
        Offset3D destinationOffset;
        Extent3D extent;
    };
}
