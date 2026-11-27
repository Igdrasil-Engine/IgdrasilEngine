#pragma once

#include <cstdint>
#include "../../Utils/EnumFlags.h"

namespace bifrost
{
    enum class QueueFamilyFlags
    {
        Graphics,
        Compute,
        Transfer,
        SparseBinding,
        Protected,
        VideoDecode,
        VideoEncode,
        OpticalFlow,
        DataGraph
    };

    DEFINE_ENUM_FLAG_OPERATORS(QueueFamilyFlags)

    struct QueueFamiliyProperties
    {
        uint32_t familyIndex;
        uint32_t queueCount;
        QueueFamilyFlags queueFlags;
    };
}
