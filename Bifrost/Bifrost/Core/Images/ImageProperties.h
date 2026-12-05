#pragma once
#include "ImageType.h"
#include "ImageTiling.h"
#include "ImageLayout.h"
#include "ImageUsageFlags.h"
#include "Extent3D.h"
#include "../Resources/Format.h"
#include "../Memory/MemoryProperty.h"
namespace bifrost
{
    struct ImageProperties
    {
        ImageType type = ImageType::Image2D;
        Format format = Format::R8G8B8A8Unorm;
        Extent3D extent;
        uint32_t mipLevels = 1;
        uint32_t arrayLayers = 1;
        uint32_t samples = 1;
        bool cubeCompatible = false;
        ImageTiling tiling = ImageTiling::Optimal;
        ImageUsageFlags usage = ImageUsageFlags::None;
        ImageLayout initialLayout = ImageLayout::Undefined;
        MemoryProperty requiredMemory = MemoryProperty::DeviceLocal;
        MemoryProperty preferredMemory = MemoryProperty::None;
    };
}
