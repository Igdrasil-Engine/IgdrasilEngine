#pragma once

#include <Windows.h>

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

#if defined(_WIN32) || defined(_WIN64)
    DEFINE_ENUM_FLAG_OPERATORS(QueueFamilyFlags)
#endif

    struct QueueFamiliyProperties
    {
        uint32_t familyIndex;
        uint32_t queueCount;
        QueueFamilyFlags queueFlags;
    };
}