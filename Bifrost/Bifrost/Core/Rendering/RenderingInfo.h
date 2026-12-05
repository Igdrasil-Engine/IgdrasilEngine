#pragma once
#include "RenderArea.h"
#include "RenderingAttachment.h"
#include <vector>
namespace bifrost
{
    struct RenderingInfo
    {
        RenderArea area;
        uint32_t layers = 1;
        std::vector<RenderingAttachment> colors;
        const RenderingAttachment* depth = nullptr;
        const RenderingAttachment* stencil = nullptr;
    };
}
